using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CookGuideAPI.Models
{
    public class AccountsModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? IDAccount { get; set; }

        public string? Email { get; set; }

        public string? Password { get; set; }
    }
}
