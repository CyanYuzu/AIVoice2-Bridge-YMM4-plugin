using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using AIVoice2Bridge.YMM4.Bridge;

namespace AIVoice2Bridge.YMM4.Views;

public sealed class AIVoice2SettingsView : UserControl
{
    private readonly AIVoice2Settings settings;
    private readonly List<Button> actionButtons = new();
    private readonly TextBox timeoutInput;
    private CancellationTokenSource? actionCancellation;
    private bool isWorking;

    public AIVoice2SettingsView(AIVoice2Settings settings)
    {
        this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
        DataContext = settings;
        MinWidth = 360;

        var panel = new StackPanel { Margin = new Thickness(12) };
        panel.Children.Add(Paragraph(UiText.StartEditor, 0));

        panel.Children.Add(LabelFor(UiText.SessionFile));
        var sessionInput = new TextBox
        {
            Margin = new Thickness(0, 0, 0, 4),
            MinWidth = 300,
            ToolTip = UiText.Format(UiText.DefaultSessionPath, @"%LOCALAPPDATA%\AIVoice2Bridge\v2\editor-session.json")
        };
        sessionInput.SetBinding(TextBox.TextProperty, EditBinding(nameof(AIVoice2Settings.SessionPath)));
        panel.Children.Add(sessionInput);

        panel.Children.Add(LabelFor(UiText.Timeout));
        timeoutInput = new TextBox
        {
            Width = 110,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 0, 0, 8)
        };
        var timeoutBinding = EditBinding(nameof(AIVoice2Settings.SynthesisTimeoutSeconds));
        timeoutBinding.ValidationRules.Add(new TimeoutRule());
        timeoutInput.SetBinding(TextBox.TextProperty, timeoutBinding);
        panel.Children.Add(timeoutInput);

        var verify = new CheckBox
        {
            Content = UiText.VerifyHash,
            Margin = new Thickness(0, 0, 0, 8),
            ToolTip = UiText.VerifyHashHint
        };
        verify.SetBinding(CheckBox.IsCheckedProperty, EditBinding(nameof(AIVoice2Settings.VerifyOutputHash)));
        panel.Children.Add(verify);

        var actions = new WrapPanel { Margin = new Thickness(0, 4, 0, 8) };
        AddAction(actions, UiText.CheckConnection, token => settings.CheckConnectionAsync(token));
        AddAction(actions, UiText.RefreshVoices, settings.RefreshVoicesAsync);
        AddAction(actions, UiText.Recover, settings.RecoverAsync);
        panel.Children.Add(actions);
        panel.Children.Add(Paragraph(UiText.RecoverHint, 0));

        panel.Children.Add(LabelFor(UiText.Voices));
        var voices = new DataGrid
        {
            AutoGenerateColumns = false,
            IsReadOnly = true,
            CanUserAddRows = false,
            CanUserDeleteRows = false,
            CanUserReorderColumns = false,
            HeadersVisibility = DataGridHeadersVisibility.Column,
            MinHeight = 130,
            MaxHeight = 260,
            Margin = new Thickness(0, 0, 0, 8)
        };
        voices.SetBinding(ItemsControl.ItemsSourceProperty, new Binding(nameof(AIVoice2Settings.CachedVoices)));
        voices.Columns.Add(new DataGridTextColumn { Header = UiText.VoiceName, Binding = new Binding("Name"), MinWidth = 90 });
        voices.Columns.Add(new DataGridTextColumn { Header = UiText.VoiceId, Binding = new Binding("Id"), MinWidth = 150 });
        voices.Columns.Add(new DataGridTextColumn
        {
            Header = UiText.Styles,
            Binding = new Binding("Styles") { Converter = new StylesConverter() },
            MinWidth = 80
        });
        voices.Columns.Add(new DataGridTextColumn { Header = UiText.SampleRate, Binding = new Binding("SampleRate"), MinWidth = 80 });
        voices.Columns.Add(new DataGridCheckBoxColumn { Header = UiText.Available, Binding = new Binding("Available"), MinWidth = 45 });
        panel.Children.Add(voices);

        panel.Children.Add(LabelFor(UiText.Status));
        var status = Paragraph("", 0);
        status.SetBinding(TextBlock.TextProperty, new Binding(nameof(AIVoice2Settings.LastStatus)));
        panel.Children.Add(status);

        Content = new ScrollViewer
        {
            Content = panel,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto
        };
        Unloaded += (_, _) => actionCancellation?.Cancel();
    }

    private void AddAction(Panel panel, string caption, Func<CancellationToken, Task> action)
    {
        var button = new Button
        {
            Content = caption,
            Padding = new Thickness(10, 4, 10, 4),
            Margin = new Thickness(0, 0, 8, 4),
            MinHeight = 28
        };
        actionButtons.Add(button);
        panel.Children.Add(button);
        button.Click += async (_, _) =>
        {
            if (isWorking) return;
            timeoutInput.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            if (Validation.GetHasError(timeoutInput))
            {
                settings.LastStatus = UiText.TimeoutRange;
                return;
            }
            isWorking = true;
            foreach (var item in actionButtons) item.IsEnabled = false;
            using var cancellation = new CancellationTokenSource();
            actionCancellation = cancellation;
            settings.LastStatus = UiText.Working;
            try { await action(cancellation.Token); }
            catch (OperationCanceledException) { settings.LastStatus = UiText.Cancelled; }
            catch (BridgeException error) { settings.LastStatus = error.Message; }
            catch (Exception error) { settings.LastStatus = UiText.Format(UiText.OperationFailed, error.Message); }
            finally
            {
                actionCancellation = null;
                isWorking = false;
                foreach (var item in actionButtons) item.IsEnabled = true;
            }
        };
    }

    private static Binding EditBinding(string property) => new(property)
    {
        Mode = BindingMode.TwoWay,
        UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
        ValidatesOnExceptions = true,
        NotifyOnValidationError = true
    };

    private static TextBlock LabelFor(string text) => new()
    {
        Text = text,
        Margin = new Thickness(0, 10, 0, 5),
        FontWeight = FontWeights.SemiBold,
        TextWrapping = TextWrapping.Wrap
    };

    private static TextBlock Paragraph(string text, double topMargin) => new()
    {
        Text = text,
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(0, topMargin, 0, 5)
    };

    private sealed class TimeoutRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo) =>
            int.TryParse(value?.ToString(), NumberStyles.Integer, cultureInfo, out int seconds)
            && seconds is >= 10 and <= 3600
                ? ValidationResult.ValidResult
                : new ValidationResult(false, UiText.TimeoutRange);
    }

    private sealed class StylesConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is IEnumerable<string> styles ? string.Join(", ", styles) : "";
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}
