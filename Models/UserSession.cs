namespace EventEaseApp.Models
{
    public class UserSession
    {
        public string? UserName { get; set; }
        public bool IsRegistered { get; set; }

        public void RegisterUser(string name)
        {
            UserName = name;
            IsRegistered = true;
        }
    }
}