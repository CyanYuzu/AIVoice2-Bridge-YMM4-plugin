using System;

namespace AIVoice2Bridge.YMM4.Bridge;

public sealed class BridgeException : Exception
{
    public BridgeError Error { get; }
    public string Code => Error.Code;
    public string? JobId { get; }

    public BridgeException(BridgeError error, string? jobId = null, Exception? innerException = null)
        : base(Explain(error) + (jobId is null ? "" : UiText.Format(UiText.JobId, jobId)), innerException)
    {
        Error = error;
        JobId = jobId;
    }

    private static string Explain(BridgeError error)
    {
        string hint = error.Code switch
        {
            "EDITOR_NOT_READY" => UiText.EditorNotReady,
            "EDITOR_UNAVAILABLE" => UiText.EditorUnavailable,
            "ACCESS_DENIED" => UiText.AccessDenied,
            "PROTOCOL_MISMATCH" => UiText.ProtocolMismatch,
            "VOICE_NOT_INSTALLED" => UiText.VoiceUnavailable,
            "INVALID_PARAMETER" => UiText.InvalidParameter,
            "INVALID_TEXT" => UiText.InvalidText,
            "INVALID_OUTPUT" => UiText.InvalidOutput,
            "OUTPUT_EXISTS" or "OUTPUT_RESERVED" => UiText.OutputOccupied,
            "QUEUE_FULL" => UiText.QueueFull,
            "BUSY" => UiText.EditorBusy,
            "EDITOR_EXITED" => UiText.EditorExited,
            "OPERATION_TIMEOUT" => UiText.OperationTimeout,
            "SYNTHESIS_TIMEOUT" => UiText.SynthesisTimeout,
            "CANCELLATION_UNCONFIRMED" => UiText.CancelUnconfirmed,
            "JOB_NOT_FOUND" => UiText.JobMissing,
            "INVALID_RESPONSE" => UiText.InvalidResponse,
            "RESPONSE_TOO_LARGE" => UiText.LargeResponse,
            _ => UiText.SynthesisFailed
        };
        return $"{hint} [{error.Code}]" + (string.IsNullOrWhiteSpace(error.Message) ? "" : $" {error.Message}");
    }
}
