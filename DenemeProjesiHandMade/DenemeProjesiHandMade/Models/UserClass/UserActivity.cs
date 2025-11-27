namespace DenemeProjesiHandMade.Models.UserClass;
public class UserActivity : EntityBase
{
    public long UserId { get; set; }
    public string Action { get; set; } // Login, Logout, Password Change gibi
    public string IPAddress { get; set; }
}
