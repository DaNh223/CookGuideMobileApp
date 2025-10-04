using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CookGuideAPI.Models
{
    public class UsersModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? IDUser { get; set; }

        public string? Name { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [ForeignKey("Account")]
        public int? IDAccount { get; set; }
        public virtual AccountsModel? Account { get; set; }
    }
}
