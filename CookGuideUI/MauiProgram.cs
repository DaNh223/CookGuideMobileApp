using CookGuideUI.View;
using Microsoft.Extensions.Logging;

namespace CookGuideUI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.Services.AddSingleton<HomePage>();
            builder.Services.AddSingleton<DishesAddPage>();
            builder.Services.AddSingleton<ProfilePage>();
            builder.Services.AddSingleton<SigninPage>();
            builder.Services.AddSingleton<SignupPage>();
            builder.Services.AddSingleton<UpdateInfoPage>();
            builder.Services.AddSingleton<WishListPage>();
            builder.Services.AddSingleton<MyDishesPage>();
            builder.Services.AddSingleton<ChangePassPage>();
            builder.Services.AddSingleton<ForgotPassPage>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
