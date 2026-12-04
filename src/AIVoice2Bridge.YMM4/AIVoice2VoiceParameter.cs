using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using AIVoice2Bridge.YMM4.Bridge;
using Newtonsoft.Json;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.ItemEditor.CustomVisibilityAttributes;
using YukkuriMovieMaker.Plugin.Voice;

namespace AIVoice2Bridge.YMM4;

public enum LanguageDictionary
{
    [Display(Name = nameof(UiText.StandardDictionary), ResourceType = typeof(UiText))] Standard,
    [Display(Name = nameof(UiText.KansaiDictionary), ResourceType = typeof(UiText))] Kansai
}

public sealed class AIVoice2VoiceParameter : VoiceParameterBase
{
    private double speed = 100, pitch = 100, emphasis = 100, volume = 100;
    private LanguageDictionary language;
    private AIVoice2StyleParameter styles = new();

    [Display(Name = nameof(UiText.Speed), ResourceType = typeof(UiText), Description = nameof(UiText.SpeedHint), Order = 10)]
    [Range(50d, 400d), DefaultValue(100d), TextBoxSlider("F0", "%", 50, 400, Delay = -1)]
    public double Speed { get => speed; set => Set(ref speed, value); }

    [Display(Name = nameof(UiText.Pitch), ResourceType = typeof(UiText), Description = nameof(UiText.PitchHint), Order = 20)]
    [Range(50d, 200d), DefaultValue(100d), TextBoxSlider("F0", "%", 50, 200, Delay = -1)]
    public double Pitch { get => pitch; set => Set(ref pitch, value); }

    [Display(Name = nameof(UiText.Emphasis), ResourceType = typeof(UiText), Description = nameof(UiText.EmphasisHint), Order = 30)]
    [Range(0d, 200d), DefaultValue(100d), TextBoxSlider("F0", "%", 0, 200, Delay = -1)]
    public double Emphasis { get => emphasis; set => Set(ref emphasis, value); }

    [Display(Name = nameof(UiText.EngineVolume), ResourceType = typeof(UiText), Description = nameof(UiText.EngineVolumeHint), Order = 40)]
    [Range(0d, 200d), DefaultValue(100d), TextBoxSlider("F0", "%", 0, 200, Delay = -1)]
    public double Volume { get => volume; set => Set(ref volume, value); }

    [Display(Name = nameof(UiText.Dictionary), ResourceType = typeof(UiText), Order = 50), EnumComboBox]
    public LanguageDictionary Language { get => language; set => Set(ref language, value); }

    [Display(Name = nameof(UiText.NativeStyles), ResourceType = typeof(UiText), Description = nameof(UiText.NativeStylesHint), AutoGenerateField = true, Order = 60)]
    public AIVoice2StyleParameter Styles { get => styles; set => Set(ref styles, value ?? new()); }

    public AIVoice2VoiceParameter() { SubscribeChildUndoRedoable(styles); }

    public BridgeSynthesisParameters ToBridgeParameters(IEnumerable<string> supportedStyles)
    {
        static void Validate(double value, double min, double max, string name)
        {
            if (!double.IsFinite(value) || value < min || value > max)
                throw new BridgeException(new("INVALID_PARAMETER", UiText.Format(UiText.ParamRange, name, min, max)));
        }
        Validate(Speed, 50, 400, UiText.Speed); Validate(Pitch, 50, 200, UiText.Pitch);
        Validate(Emphasis, 0, 200, UiText.Emphasis); Validate(Volume, 0, 200, UiText.EngineVolume);
        if (!Enum.IsDefined(Language)) throw new BridgeException(new("INVALID_PARAMETER", UiText.InvalidDictionary));
        return new(Volume / 100, Speed / 100, Pitch / 100, Emphasis / 100, Styles.ToWeights(supportedStyles));
    }
}

public sealed class AIVoice2StyleParameter : VoiceParameterBase
{
    private double j, a, s, c, k, u, v, w, x;
    private string[] availableStyles = [];
    [Browsable(false)]
    public string[] AvailableStyles
    {
        get => availableStyles;
        set => Set(ref availableStyles, value ?? [], nameof(AvailableStyles), nameof(HasJ), nameof(HasA), nameof(HasS),
            nameof(HasC), nameof(HasK), nameof(HasU), nameof(HasV), nameof(HasW), nameof(HasX));
    }
    [Browsable(false), JsonIgnore] public bool HasJ => availableStyles.Contains("J", StringComparer.Ordinal);
    [Browsable(false), JsonIgnore] public bool HasA => availableStyles.Contains("A", StringComparer.Ordinal);
    [Browsable(false), JsonIgnore] public bool HasS => availableStyles.Contains("S", StringComparer.Ordinal);
    [Browsable(false), JsonIgnore] public bool HasC => availableStyles.Contains("C", StringComparer.Ordinal);
    [Browsable(false), JsonIgnore] public bool HasK => availableStyles.Contains("K", StringComparer.Ordinal);
    [Browsable(false), JsonIgnore] public bool HasU => availableStyles.Contains("U", StringComparer.Ordinal);
    [Browsable(false), JsonIgnore] public bool HasV => availableStyles.Contains("V", StringComparer.Ordinal);
    [Browsable(false), JsonIgnore] public bool HasW => availableStyles.Contains("W", StringComparer.Ordinal);
    [Browsable(false), JsonIgnore] public bool HasX => availableStyles.Contains("X", StringComparer.Ordinal);

    [Display(Name = nameof(UiText.StyleJ), ResourceType = typeof(UiText), Order = 1), Range(0d, 100d), DefaultValue(0d), TextBoxSlider("F0", "%", 0, 100, Delay = -1), ShowPropertyEditorWhen(nameof(HasJ), true)]
    public double J { get => j; set => Set(ref j, value); }
    [Display(Name = nameof(UiText.StyleA), ResourceType = typeof(UiText), Order = 2), Range(0d, 100d), DefaultValue(0d), TextBoxSlider("F0", "%", 0, 100, Delay = -1), ShowPropertyEditorWhen(nameof(HasA), true)]
    public double A { get => a; set => Set(ref a, value); }
    [Display(Name = nameof(UiText.StyleS), ResourceType = typeof(UiText), Order = 3), Range(0d, 100d), DefaultValue(0d), TextBoxSlider("F0", "%", 0, 100, Delay = -1), ShowPropertyEditorWhen(nameof(HasS), true)]
    public double S { get => s; set => Set(ref s, value); }
    [Display(Name = nameof(UiText.StyleC), ResourceType = typeof(UiText), Order = 4), Range(0d, 100d), DefaultValue(0d), TextBoxSlider("F0", "%", 0, 100, Delay = -1), ShowPropertyEditorWhen(nameof(HasC), true)]
    public double C { get => c; set => Set(ref c, value); }
    [Display(Name = nameof(UiText.StyleK), ResourceType = typeof(UiText), Order = 5), Range(0d, 100d), DefaultValue(0d), TextBoxSlider("F0", "%", 0, 100, Delay = -1), ShowPropertyEditorWhen(nameof(HasK), true)]
    public double K { get => k; set => Set(ref k, value); }
    [Display(Name = nameof(UiText.StyleU), ResourceType = typeof(UiText), Order = 6), Range(0d, 100d), DefaultValue(0d), TextBoxSlider("F0", "%", 0, 100, Delay = -1), ShowPropertyEditorWhen(nameof(HasU), true)]
    public double U { get => u; set => Set(ref u, value); }
    [Display(Name = nameof(UiText.StyleV), ResourceType = typeof(UiText), Order = 7), Range(0d, 100d), DefaultValue(0d), TextBoxSlider("F0", "%", 0, 100, Delay = -1), ShowPropertyEditorWhen(nameof(HasV), true)]
    public double V { get => v; set => Set(ref v, value); }
    [Display(Name = nameof(UiText.StyleW), ResourceType = typeof(UiText), Order = 8), Range(0d, 100d), DefaultValue(0d), TextBoxSlider("F0", "%", 0, 100, Delay = -1), ShowPropertyEditorWhen(nameof(HasW), true)]
    public double W { get => w; set => Set(ref w, value); }
    [Display(Name = nameof(UiText.StyleX), ResourceType = typeof(UiText), Order = 9), Range(0d, 100d), DefaultValue(0d), TextBoxSlider("F0", "%", 0, 100, Delay = -1), ShowPropertyEditorWhen(nameof(HasX), true)]
    public double X { get => x; set => Set(ref x, value); }

    public void AdaptTo(IEnumerable<string> supportedStyles)
    {
        var supported = supportedStyles.ToHashSet(StringComparer.Ordinal);
        if (!supported.Contains("J")) J = 0;
        if (!supported.Contains("A")) A = 0;
        if (!supported.Contains("S")) S = 0;
        if (!supported.Contains("C")) C = 0;
        if (!supported.Contains("K")) K = 0;
        if (!supported.Contains("U")) U = 0;
        if (!supported.Contains("V")) V = 0;
        if (!supported.Contains("W")) W = 0;
        if (!supported.Contains("X")) X = 0;
        AvailableStyles = supported.ToArray();
    }

    public Dictionary<string, double> ToWeights(IEnumerable<string> supportedStyles)
    {
        var supported = supportedStyles.ToHashSet(StringComparer.Ordinal);
        var all = new Dictionary<string, double> { ["J"] = J, ["A"] = A, ["S"] = S, ["C"] = C,
            ["K"] = K, ["U"] = U, ["V"] = V, ["W"] = W, ["X"] = X };
        foreach (var (key, weight) in all)
        {
            if (!double.IsFinite(weight) || weight < 0 || weight > 100)
                throw new BridgeException(new("INVALID_PARAMETER", UiText.Format(UiText.StyleRange, key)));
            if (weight > 0 && !supported.Contains(key))
                throw new BridgeException(new("INVALID_PARAMETER", UiText.Format(UiText.UnsupportedStyle, key)));
        }
        if (all.Values.Sum() > 100.000001)
            throw new BridgeException(new("INVALID_PARAMETER", UiText.StyleTotal));
        return all.Where(pair => pair.Value > 0).ToDictionary(pair => pair.Key, pair => pair.Value / 100, StringComparer.Ordinal);
    }
}
