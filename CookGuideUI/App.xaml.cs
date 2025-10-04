using CookGuideUI.Model;
using CookGuideUI.View;

namespace CookGuideUI
{
    public partial class App : Application
    {
        public static string _previousPage = nameof(HomePage);
        public static UserModel _user;
        public static AccountModel _account;
        public static DishesModel _dishes;        
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }
    }
}
