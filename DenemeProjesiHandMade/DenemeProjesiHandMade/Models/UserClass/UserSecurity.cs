using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DenemeProjesiHandMade.Models.UserClass;

public class UserSecurity : EntityBase
{
    [ForeignKey("User")]
    public long UserId { get; set; }

    [Required]
    public string PasswordHash { get; set; }

    [Required]
    public string Salt { get; set; }

    public virtual User User { get; set; }
}

