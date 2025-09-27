using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FSTeam4_Johnrick.Model.Internal;

[Table("users_information")]
public class UsersInformation
{
    
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }
    
    [Required]
    [StringLength(50)]
    public string FirstName { get; set; }
    
    [Required]
    [StringLength(50)]
    public string? MiddleName { get; set; }
    
    [Required]
    [StringLength(50)]
    public string LastName { get; set; }
    
    [Required]
    public UserLevel Level { get; set; }
    
    [Required]
    public Status Status { get; set; }
    
    public DateTime CreatedDate { get; set; }
    public DateTime UpdateDate { get; set; }
}

public enum Status
{
    [Display(Name = "Active")]
    ACTIVE,
    [Display(Name = "Inactive")]
    INACTIVE,
}

public enum UserLevel
{
    [Display(Name = "Administrator")]
    ADMINIMISTRATOR,
    
    [Display(Name = "User")]
    USER
}