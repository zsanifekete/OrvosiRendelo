namespace OrvosiRendelo.Client.Services;

public sealed class ApiNotificationService
{
    public string? ErrorMessage { get; private set; }

    public event Action? Changed;

    public void ShowError(string message)
    {
        ErrorMessage = message;
        Changed?.Invoke();
    }

    public void Dismiss()
    {
        ErrorMessage = null;
        Changed?.Invoke();
    }
}
