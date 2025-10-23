using System.ComponentModel.DataAnnotations.Schema;

namespace ToDoApp.Models.Entities
{
    [Table("UserRole")]
    public class UserRole
    {
        public int UserAccountId { get; set; }
        public UserAccount UserAccount { get; set; }

        public int RoleId { get; set; }
        public Role Role { get; set; }
    }
}
