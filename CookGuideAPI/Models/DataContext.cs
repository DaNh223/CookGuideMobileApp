using Microsoft.EntityFrameworkCore;

namespace CookGuideAPI.Models
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {

        }

        public DbSet<UsersModel> Users { get; set; }
        public DbSet<AccountsModel> Accounts { get; set; }
        public DbSet<DishesModel> Dishes { get; set; }
        public DbSet<WishlistModel> Wishlists { get; set; }
    }
}
