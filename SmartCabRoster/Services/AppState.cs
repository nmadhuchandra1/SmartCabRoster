namespace SmartCabRoster.Services;

public class AppState
{
    public string CurrentRole { get; set; } = "Employee";
    public int CurrentUserId { get; set; } = 1; // Default to first employee/driver/admin
    
    public event Action? OnChange;

    public void SetRole(string role, int userId = 1)
    {
        CurrentRole = role;
        CurrentUserId = userId;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
