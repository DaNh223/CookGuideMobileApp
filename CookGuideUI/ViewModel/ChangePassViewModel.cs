using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookGuideUI.Model;
using CookGuideUI.Services;
using CookGuideUI.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CookGuideUI.ViewModel
{
    public partial class ChangePassViewModel : ObservableObject
    {
        [ObservableProperty]
        private string currentPass = "";

        [ObservableProperty]
        private string newPass = "";

        [ObservableProperty]
        private string cofirmNewPass = "";

        [RelayCommand]
        public async Task GotoProfilePage()
        {
            await Shell.Current.GoToAsync($"//{nameof(ProfilePage)}");
        }

        readonly AccountServices accountServices = new AccountServices();

        public void ReloadPage()
        {
            CurrentPass = "";
            NewPass = "";
            CofirmNewPass = "";
        }

        [RelayCommand]
        public async Task ChangePass()
        {
            try
            {
                string? pass = App._account.Password;
                if (string.IsNullOrWhiteSpace(CurrentPass) || string.IsNullOrWhiteSpace(NewPass) || string.IsNullOrEmpty(CofirmNewPass))
                {
                    await Shell.Current.DisplayAlert("Thông báo", "Vui lòng nhập đầy đủ thông tin", "OK");
                    return;
                }
                if (pass.Trim() != CurrentPass)
                {
                    await Shell.Current.DisplayAlert("Lỗi", "Mật khẩu hiện tại không chính xác", "OK");
                    return;
                }

                if (NewPass.Trim().Length < 8)
                {
                    await Shell.Current.DisplayAlert("Lỗi", "Mật khẩu phải có ít nhất 8 ký tự", "OK");
                    return;
                }

                if (NewPass.Trim() != CofirmNewPass)
                {
                    await Shell.Current.DisplayAlert("Lỗi", "Xác nhận mật khẩu không chính xác", "OK");
                    return;
                }


                AccountModel infoChange = App._account;

                infoChange.Password = NewPass.Trim();

                await accountServices.ChangePassAccount(infoChange);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", "Lỗi không xác định" + ex.Message, "OK");
                return;
            }
        }
    }
}
