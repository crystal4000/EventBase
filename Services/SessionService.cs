public class SessionService
{
    public string UserName { get; private set; } = "";
    public string UserEmail { get; private set; } = "";
    public string UserCompany { get; private set; } = "";
    public bool IsRegistered { get; private set; } = false;

    private List<int> RegisteredEventIds { get; set; } = new();

    public void SetUser(string name, string email, string company)
    {
        UserName = name;
        UserEmail = email;
        UserCompany = company;
        IsRegistered = true;
    }

    public void RegisterForEvent(int eventId)
    {
        if (!RegisteredEventIds.Contains(eventId))
            RegisteredEventIds.Add(eventId);
    }

    public bool IsRegisteredForEvent(int eventId) => RegisteredEventIds.Contains(eventId);

    public List<int> GetRegisteredEventIds() => RegisteredEventIds;

    public void ClearSession()
    {
        UserName = "";
        UserEmail = "";
        UserCompany = "";
        IsRegistered = false;
        RegisteredEventIds.Clear();
    }
}