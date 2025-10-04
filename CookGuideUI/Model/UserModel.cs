
namespace CookGuideUI.Model
{
    public partial class UserModel
    {
        public int? IDUser { get; set; }

        public string? Name { get; set; }

        public int? IDAccount { get; set; }
        public virtual AccountModel Account { get; set; }
    }
}
