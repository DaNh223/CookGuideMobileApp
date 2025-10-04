using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookGuideUI.Model;
using CookGuideUI.Services;
using CookGuideUI.View;

namespace CookGuideUI.ViewModel
{
    public partial class UpdateInfoViewModel : ObservableObject
    {
        [ObservableProperty]
        private string name = "";

        [ObservableProperty]
        private string email = "";

        readonly UserServices userServices = new UserServices();

        public void ReloadPage()
        {
            Name = "";
            Email = "";
        }

        [RelayCommand]
        public async Task UpdateInfo()
        {
            try
            {
                if (App._user != null)
                {
                    UserModel updateModel = App._user;
                    updateModel.Name = Name;
                    updateModel.Account.Email = Email;

                    await userServices.UpdateUser(updateModel);

                }
            }
            catch (Exception ex)
            {

                await Shell.Current.DisplayAlert("Lỗi", "Lỗi không xác định" + ex.Message, "OK");
                return;
            }
        }


        [RelayCommand]
        public async Task GotoProfilePage()
        {
            await Shell.Current.GoToAsync($"//{nameof(ProfilePage)}");
        }


    }
}
