namespace REPOSuite.Core.Runtime;

public sealed class RuntimeCallbackFailure
{
    public RuntimeCallbackFailure(string phase, string handler, string exceptionType, string message, int count)
    {
        Phase = string.IsNullOrWhiteSpace(phase) ? "unknown" : phase.Trim();
        Handler = string.IsNullOrWhiteSpace(handler) ? "unknown" : handler.Trim();
        ExceptionType = string.IsNullOrWhiteSpace(exceptionType) ? "Exception" : exceptionType.Trim();
        Message = message ?? string.Empty;
        Count = count < 1 ? 1 : count;
    }

    public string Phase { get; }

    public string Handler { get; }

    public string ExceptionType { get; }

    public string Message { get; }

    public int Count { get; }
}
