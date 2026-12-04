using System.Globalization;
using YukkuriMovieMaker.Settings;

namespace AIVoice2Bridge.YMM4;

// DisplayAttribute needs public static string properties. Keep every locale in this DLL.
public static class UiText
{
    private static string Translate(string zh, string ja, string en) =>
        (YMMSettings.Default.Language switch
        {
            Language.ZhCn or Language.ZhTw => "zh",
            Language.JaJp => "ja",
            Language.Default => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName,
            _ => "en"
        }) switch
        {
            "zh" => zh,
            "ja" => ja,
            _ => en
        };

    internal static string Format(string format, params object[] values) =>
        string.Format(CultureInfo.CurrentCulture, format, values);

    public static string StartEditor => Translate(
        "打开已安装桥接 DLL 的 A.I.VOICE2 Editor，等待授权和声库加载。",
        "ブリッジ DLL を導入した A.I.VOICE2 Editor を起動し、認証とボイスライブラリの読み込みが完了するまで待ってください。",
        "Open A.I.VOICE2 Editor with the bridge DLL installed and wait for licensing and voice libraries to load.");

    public static string SessionFile => Translate(
        "会话文件（留空自动查找）",
        "セッションファイル（空欄で自動検出）",
        "Session file (leave blank to detect automatically)");

    public static string DefaultSessionPath => Translate(
        "默认路径：{0}",
        "既定のパス: {0}",
        "Default path: {0}");

    public static string Timeout => Translate(
        "单条合成超时（10–3600 秒）",
        "1 件あたりの合成タイムアウト（10～3600 秒）",
        "Synthesis timeout per request (10–3600 seconds)");

    public static string TimeoutRange => Translate(
        "请输入 10 至 3600 之间的整数。",
        "10～3600 の整数を入力してください。",
        "Enter a whole number from 10 to 3600.");

    public static string VerifyHash => Translate(
        "校验 WAV 的 SHA-256",
        "WAV の SHA-256 を検証",
        "Verify the WAV SHA-256");

    public static string VerifyHashHint => Translate(
        "将 WAV 的 SHA-256 与编辑器返回的值比较。",
        "WAV の SHA-256 をエディターが返した値と照合します。",
        "Compare the WAV SHA-256 with the hash returned by the editor.");

    public static string CheckConnection => Translate(
        "检查连接",
        "接続を確認",
        "Check connection");

    public static string RefreshVoices => Translate(
        "更新声库",
        "ボイス一覧を更新",
        "Refresh voices");

    public static string Recover => Translate(
        "空闲时恢复引擎",
        "待機中にエンジンを復旧",
        "Recover engine when idle");

    public static string RecoverHint => Translate(
        "恢复只重建桥接器的合成上下文。请等待当前任务完成。",
        "復旧時はブリッジの合成コンテキストだけを再作成します。実行中のタスクが完了するまでお待ちください。",
        "Recovery recreates the bridge’s synthesis context. Wait for active tasks to finish first.");

    public static string Voices => Translate(
        "声库",
        "ボイスライブラリ",
        "Voices");

    public static string VoiceName => Translate(
        "名称",
        "名前",
        "Name");

    public static string VoiceId => Translate(
        "声库 ID",
        "ボイス ID",
        "Voice ID");

    public static string Styles => Translate(
        "风格",
        "スタイル",
        "Styles");

    public static string SampleRate => Translate(
        "采样率 / Hz",
        "サンプルレート / Hz",
        "Sample rate / Hz");

    public static string Available => Translate(
        "可用",
        "利用可能",
        "Available");

    public static string Status => Translate(
        "连接状态",
        "接続状態",
        "Connection status");

    public static string Working => Translate(
        "处理中…",
        "処理中…",
        "Working…");

    public static string Cancelled => Translate(
        "操作已取消。",
        "操作をキャンセルしました。",
        "Operation cancelled.");

    public static string OperationFailed => Translate(
        "操作失败：{0}",
        "操作に失敗しました: {0}",
        "Operation failed: {0}");

    public static string Connected => Translate(
        "已连接 {0}（PID {1}，协议 {2}）。{3}，排队 {4} 项。",
        "{0} に接続しました（PID {1}、プロトコル {2}）。{3}。待機中: {4} 件。",
        "Connected to {0} (PID {1}, protocol {2}). {3}. Queued: {4}.");

    public static string Synthesizing => Translate(
        "正在合成",
        "合成中",
        "Synthesizing");

    public static string Idle => Translate(
        "空闲",
        "待機中",
        "Idle");

    public static string Refreshed => Translate(
        "已更新声库：{0} 个可用，共 {1} 个（Editor PID {2}）。",
        "ボイス一覧を更新しました: {1} 件中 {0} 件が利用可能です（Editor PID {2}）。",
        "Voice list updated: {0} of {1} available (Editor PID {2}).");

    public static string Recovered => Translate(
        "合成上下文已恢复。",
        "合成コンテキストを復旧しました。",
        "The synthesis context has been recovered.");

    public static string StandardDictionary => Translate(
        "标准日语词典",
        "標準語辞書",
        "Standard Japanese dictionary");

    public static string KansaiDictionary => Translate(
        "关西词典",
        "関西弁辞書",
        "Kansai Japanese dictionary");

    public static string Speed => Translate(
        "语速",
        "話速",
        "Speed");

    public static string SpeedHint => Translate(
        "原厂合成语速，默认 100%。",
        "合成時の話速です。既定値は 100% です。",
        "Native synthesis speed. The default is 100%.");

    public static string Pitch => Translate(
        "音高",
        "音高",
        "Pitch");

    public static string PitchHint => Translate(
        "原厂合成音高，默认 100%。",
        "合成時の音の高さです。既定値は 100% です。",
        "Native synthesis pitch. The default is 100%.");

    public static string Emphasis => Translate(
        "抑扬",
        "抑揚",
        "Intonation");

    public static string EmphasisHint => Translate(
        "调整 A.I.VOICE2 的抑扬参数。",
        "A.I.VOICE2 の抑揚を調整します。",
        "Adjusts the A.I.VOICE2 intonation parameter.");

    public static string EngineVolume => Translate(
        "引擎音量",
        "エンジン音量",
        "Engine volume");

    public static string EngineVolumeHint => Translate(
        "调整合成增益。YMM4 音轨音量单独设置。",
        "合成時の音量を調整します。タイムラインの音量とは別の設定です。",
        "Adjusts synthesis gain independently of the YMM4 track volume.");

    public static string Dictionary => Translate(
        "语言词典",
        "言語辞書",
        "Language dictionary");

    public static string NativeStyles => Translate(
        "原生风格",
        "ボイススタイル",
        "Voice styles");

    public static string NativeStylesHint => Translate(
        "只显示当前声库支持的风格。总权重不能超过 100%。全部设为 0 时使用默认风格。",
        "選択したボイスで使えるスタイルだけを表示します。合計は 100% 以下です。すべて 0% の場合は既定のスタイルを使います。",
        "Only styles supported by the selected voice are shown. The total cannot exceed 100%. Set all weights to 0% to use the default style.");

    public static string Style => Translate(
        "风格 {0}",
        "スタイル {0}",
        "Style {0}");

    public static string ParamRange => Translate(
        "{0}须在 {1}% 至 {2}% 范围内。",
        "{0}は {1}%～{2}% の範囲で指定してください。",
        "Set {0} between {1}% and {2}%.");

    public static string InvalidDictionary => Translate(
        "不支持该语言词典。",
        "その言語辞書はサポートされていません。",
        "This language dictionary is unsupported.");

    public static string StyleRange => Translate(
        "风格 {0} 的权重须在 0% 至 100% 之间。",
        "スタイル {0} の重みは 0%～100% の範囲で指定してください。",
        "Set the weight for style {0} between 0% and 100%.");

    public static string UnsupportedStyle => Translate(
        "此声库不支持风格 {0}，请将其权重清零。",
        "このボイスはスタイル {0} に対応していません。重みを 0% にしてください。",
        "This voice does not support style {0}. Set its weight to 0%.");

    public static string StyleTotal => Translate(
        "风格总权重不能超过 100%。",
        "スタイルの重みの合計は 100% 以下にしてください。",
        "The total style weight cannot exceed 100%.");

    public static string ReadingUnsupported => Translate(
        "桥接接口接收台词原文，目前不提供读音或音素编辑。",
        "ブリッジは台詞の原文を受け取ります。読みや音素の編集には対応していません。",
        "The bridge accepts the original text. Reading and phoneme editing are unavailable.");

    public static string WrongParameters => Translate(
        "请重新选择 A.I.VOICE2 声库的语音参数。",
        "A.I.VOICE2 ボイスに対応する音声パラメーターを選び直してください。",
        "Select voice parameters compatible with the A.I.VOICE2 voice.");

    public static string FileExists => Translate(
        "YMM4 指定的输出文件已存在。",
        "YMM4 が指定した出力ファイルは既に存在します。",
        "The output file specified by YMM4 already exists.");

    public static string BadDirectory => Translate(
        "输出目录无效。",
        "出力先フォルダーが無効です。",
        "The output directory is invalid.");

    public static string BadWave => Translate(
        "A.I.VOICE2 返回的文件须为 48 kHz、16 位 PCM、单声道 WAV。",
        "A.I.VOICE2 から 48 kHz、16 ビット PCM、モノラルの WAV が返されませんでした。",
        "A.I.VOICE2 did not return a 48 kHz, 16-bit PCM, mono WAV.");

    public static string BadWaveHash => Translate(
        "A.I.VOICE2 导出的 WAV 未通过 SHA-256 校验。",
        "A.I.VOICE2 が出力した WAV の SHA-256 が一致しません。",
        "The SHA-256 of the exported A.I.VOICE2 WAV does not match.");

    public static string JobId => Translate(
        "（任务：{0}）",
        "（タスク: {0}）",
        " (job: {0})");

    public static string EditorNotReady => Translate(
        "A.I.VOICE2 Editor 尚未就绪。请等待授权和声库加载后重试。",
        "A.I.VOICE2 Editor の準備ができていません。認証とボイスライブラリの読み込みが完了してから再試行してください。",
        "A.I.VOICE2 Editor is not ready. Wait for licensing and voice libraries to load, then try again.");

    public static string EditorUnavailable => Translate(
        "无法连接 A.I.VOICE2 Editor。请确认已安装桥接 DLL 并打开 Editor。",
        "A.I.VOICE2 Editor に接続できません。ブリッジ DLL を導入し、Editor を起動してください。",
        "Cannot connect to A.I.VOICE2 Editor. Check that the bridge DLL is installed and the editor is open.");

    public static string AccessDenied => Translate(
        "无法访问本地管道。请以同一 Windows 用户和相同权限运行 YMM4 和 Editor。",
        "ローカルの名前付きパイプにアクセスできません。YMM4 と Editor を同じ Windows ユーザー、同じ権限で起動してください。",
        "Cannot access the local pipe. Run YMM4 and the editor as the same Windows user with the same privilege level.");

    public static string ProtocolMismatch => Translate(
        "桥接协议不匹配。请安装支持协议 2 的 Editor DLL。",
        "ブリッジのプロトコルが一致しません。プロトコル 2 に対応する Editor 用 DLL を導入してください。",
        "Bridge protocol mismatch. Install the Editor DLL that supports protocol 2.");

    public static string VoiceUnavailable => Translate(
        "声库不可用。请在 Editor 中检查安装和授权，再刷新声库。",
        "ボイスを利用できません。Editor でインストールと認証を確認し、ボイス一覧を更新してください。",
        "The voice is unavailable. Check installation and licensing in the editor, then refresh voices.");

    public static string InvalidParameter => Translate(
        "语音参数无效。请检查参数范围和风格权重，或恢复默认值。",
        "音声パラメーターが無効です。設定範囲とスタイルの重みを確認するか、既定値に戻してください。",
        "Invalid voice parameters. Check the ranges and style weights, or restore defaults.");

    public static string InvalidText => Translate(
        "台词必须为 1 至 48000 个 UTF-8 字节，且不能包含 NUL 字符。",
        "台詞は UTF-8 で 1～48000 バイトに収め、NUL 文字を含めないでください。",
        "Text must be 1–48,000 UTF-8 bytes and must not contain NUL.");

    public static string InvalidOutput => Translate(
        "输出须使用扩展名为 .wav 的绝对路径。",
        "出力先には拡張子 .wav の絶対パスを指定してください。",
        "Use an absolute output path ending in .wav.");

    public static string OutputOccupied => Translate(
        "输出路径已存在或被占用。请使用新的 WAV 文件名。",
        "出力先のファイルが既に存在するか、使用中です。別の WAV ファイル名を指定してください。",
        "The output path already exists or is reserved. Use a new WAV filename.");

    public static string QueueFull => Translate(
        "合成队列已满。请等待部分任务完成后重试。",
        "合成キューがいっぱいです。いくつかのタスクが完了してから再試行してください。",
        "The synthesis queue is full. Wait for tasks to finish, then try again.");

    public static string EditorBusy => Translate(
        "Editor 中仍有合成任务。请等待任务完成后再恢复。",
        "Editor で合成タスクが実行中です。完了してから復旧してください。",
        "The editor still has synthesis tasks. Wait for them to finish before recovering.");

    public static string EditorExited => Translate(
        "Editor 在任务完成前退出。请重新打开 Editor 并检查输出后重试。",
        "タスク完了前に Editor が終了しました。Editor を再起動し、出力先を確認してから再試行してください。",
        "The editor exited before the task completed. Reopen it and check the output before retrying.");

    public static string OperationTimeout => Translate(
        "等待 Editor API 回复超时。请检查 Editor 是否仍在响应。",
        "Editor API の応答がタイムアウトしました。Editor が応答しているか確認してください。",
        "The Editor API did not respond in time. Check that the editor is still responding.");

    public static string SynthesisTimeout => Translate(
        "合成超时，当前任务已结束。可缩短台词后重试。",
        "合成がタイムアウトし、タスクは終了しました。台詞を短くして再試行してください。",
        "Synthesis timed out and the task has ended. Try again with shorter text.");

    public static string CancelUnconfirmed => Translate(
        "未能确认任务已结束。重试前请先查询该任务。",
        "タスクの終了を確認できませんでした。再試行の前にタスクの状態を確認してください。",
        "The task could not be confirmed stopped. Check its status before retrying.");

    public static string JobMissing => Translate(
        "Editor 未找到此任务。请检查任务记录是否仍在。",
        "Editor にタスクが見つかりません。タスク記録が残っているか確認してください。",
        "The editor could not find the task. Check that its history is still available.");

    public static string InvalidResponse => Translate(
        "Editor API 回复无法识别。请检查桥接 DLL 版本。",
        "Editor API の応答を解析できません。ブリッジ DLL のバージョンを確認してください。",
        "The Editor API response could not be read. Check the bridge DLL version.");

    public static string LargeResponse => Translate(
        "Editor API 回复超出大小限制。",
        "Editor API の応答がサイズ上限を超えました。",
        "The Editor API response exceeded the size limit.");

    public static string SynthesisFailed => Translate(
        "A.I.VOICE2 合成失败。请检查 Editor 状态和语音参数。",
        "A.I.VOICE2 の合成に失敗しました。Editor の状態と音声パラメーターを確認してください。",
        "A.I.VOICE2 synthesis failed. Check the editor and voice parameters.");

    public static string BadClientTimeout => Translate(
        "API 超时和轮询间隔须为正数，且不超过 Int32 毫秒上限。",
        "API のタイムアウトとポーリング間隔は正の値で、Int32 のミリ秒上限を超えないようにしてください。",
        "API timeouts and polling intervals must be positive and within the Int32 millisecond limit.");

    public static string UnexpectedOutput => Translate(
        "任务返回了不同的 WAV 路径。",
        "タスクが指定と異なる WAV パスを返しました。",
        "The task returned a different WAV path.");

    public static string TaskCancelled => Translate(
        "合成任务已取消。",
        "合成タスクをキャンセルしました。",
        "The synthesis task was cancelled.");

    public static string TaskState => Translate(
        "任务状态：{0}",
        "タスクの状態: {0}",
        "Task state: {0}");

    public static string TaskEnded => Translate(
        "合成任务已确认结束。",
        "合成タスクの終了を確認しました。",
        "The synthesis task has stopped.");

    public static string CancelDetail => Translate(
        "无法确认任务 {0} 已结束：{1}",
        "タスク {0} の終了を確認できませんでした: {1}",
        "Could not confirm that job {0} stopped: {1}");

    public static string RequestLimit => Translate(
        "请求为 {0} 字节，上限为 {1} 字节。",
        "リクエストは {0} バイトです。上限は {1} バイトです。",
        "Request size is {0} bytes. The limit is {1} bytes.");

    public static string PipeTimeout => Translate(
        "连接本地命名管道超时。",
        "ローカルの名前付きパイプへの接続がタイムアウトしました。",
        "The local named pipe connection timed out.");

    public static string PipeClosed => Translate(
        "管道在回复完成前关闭。",
        "応答を受信し終わる前にパイプが閉じられました。",
        "The pipe closed before the response was complete.");

    public static string MissingOk => Translate(
        "缺少布尔类型的 ok 字段。",
        "真偽値の ok フィールドがありません。",
        "The Boolean ok field is missing.");

    public static string MissingError => Translate(
        "缺少 error 字段。",
        "error フィールドがありません。",
        "The error field is missing.");

    public static string MissingResult => Translate(
        "缺少 result 字段。",
        "result フィールドがありません。",
        "The result field is missing.");

    public static string EmptyResult => Translate(
        "result 为空。",
        "result が空です。",
        "The result field was empty.");

    public static string SessionTooLarge => Translate(
        "会话文件超出大小限制。",
        "セッションファイルがサイズ上限を超えました。",
        "The session file exceeded the size limit.");

    public static string BadSession => Translate(
        "会话文件与 DLL 协议不匹配。",
        "セッションファイルが DLL のプロトコルと一致しません。",
        "The session file does not match the DLL protocol.");

    public static string InvalidNumeric => Translate(
        "参数须为有限数值。每项风格权重须在 0 到 1 之间，总和不能超过 1。",
        "パラメーターは有限値で指定してください。各スタイルの重みは 0～1、合計は 1 以下です。",
        "Parameters must be finite. Each style weight must be between 0 and 1, with a total of at most 1.");

    public static string BadJobId => Translate(
        "任务 ID 须为 1 至 100 个 ASCII 字母、数字、下划线或连字符。",
        "タスク ID には ASCII の英数字、アンダースコア、ハイフンを 1～100 文字で指定してください。",
        "Use 1–100 ASCII letters, digits, underscores, or hyphens for the job ID.");

    public static string StyleJ => Format(Style, "J");
    public static string StyleA => Format(Style, "A");
    public static string StyleS => Format(Style, "S");
    public static string StyleC => Format(Style, "C");
    public static string StyleK => Format(Style, "K");
    public static string StyleU => Format(Style, "U");
    public static string StyleV => Format(Style, "V");
    public static string StyleW => Format(Style, "W");
    public static string StyleX => Format(Style, "X");
}
