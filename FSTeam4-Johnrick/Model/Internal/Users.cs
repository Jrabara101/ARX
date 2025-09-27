using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FSTeam4_Johnrick.Model.Internal;

[Table("users")]
public class Users
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }
    
    [Required]
    [ForeignKey("Credentials")]
    public Guid CredentialId { get; set; }
    
    [Required]
    [ForeignKey("UsersInformation")]
    public Guid UserId { get; set; }
    
    public virtual UsersCredentials Credentials { get; set; }
    public virtual UsersInformation UsersInformation { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
    
}