using CookGuideUI.View;

namespace CookGuideUI
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(DishesAddPage), typeof(DishesAddPage));
            Routing.RegisterRoute(nameof(ProfilePage), typeof(ProfilePage));
            Routing.RegisterRoute(nameof(SigninPage), typeof(SigninPage));
            Routing.RegisterRoute(nameof(SignupPage), typeof(SignupPage));
            Routing.RegisterRoute(nameof(UpdateInfoPage), typeof(UpdateInfoPage));
            Routing.RegisterRoute(nameof(WishListPage), typeof(WishListPage));
            Routing.RegisterRoute(nameof(MyDishesPage), typeof(MyDishesPage));
            Routing.RegisterRoute(nameof(ChangePassPage), typeof(ChangePassPage));
            Routing.RegisterRoute(nameof(ForgotPassPage), typeof(ForgotPassPage));
        }
    }
}
