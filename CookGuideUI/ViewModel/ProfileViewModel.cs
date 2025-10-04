using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookGuideUI.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CookGuideUI.ViewModel
{
    public partial class ProfileViewModel : ObservableObject
    {
        [ObservableProperty]
        private string? nameUser = "";

        public void LoadUser()
        {
            if(App._user != null)
            {
                NameUser = App._user.Name;
            }
        }

        [RelayCommand]
        public async Task GotoUpdateInfoPage()
        {
            await Shell.Current.GoToAsync($"//{nameof(UpdateInfoPage)}");
        }

        [RelayCommand]
        public async Task GotoWishListPage()
        {
            await Shell.Current.GoToAsync($"//{nameof(WishListPage)}");
        }

        [RelayCommand]
        public async Task GotMyDishesPage()
        {
            await Shell.Current.GoToAsync($"//{nameof(MyDishesPage)}");
        }

        [RelayCommand]
        public async Task GotoChangePassPage()
        {
            await Shell.Current.GoToAsync($"//{nameof(ChangePassPage)}");
        }

        [RelayCommand]
        public async Task GotoSigninPage()
        {
            await Shell.Current.GoToAsync($"//{nameof(SigninPage)}");
        }
    }
}
