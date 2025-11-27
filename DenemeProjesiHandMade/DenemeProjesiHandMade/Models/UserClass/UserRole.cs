namespace DenemeProjesiHandMade.Models.UserClass;
public class Role : EntityBase
{
    public string Name { get; set; }
}

public class UserRole : EntityBase
{
    public long UserId { get; set; }
    public long RoleId { get; set; }
    public virtual User User { get; set; }
    public virtual Role Role { get; set; }
}
public static class UserSeed
{
    public const string Admin = "Admin";
    public const string User = "User";
    public const string Moderator = "Moderator";
}