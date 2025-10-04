using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookGuideUI.Model;
using CookGuideUI.Services;
using CookGuideUI.View;
using Microsoft.Maui.ApplicationModel.Communication;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CookGuideUI.ViewModel
{
    public partial class SigninViewModel : ObservableObject
    {
        public UserServices userServices = new UserServices();

        [ObservableProperty]
        private string email = "";

        [ObservableProperty]
        private string password = "";

        [RelayCommand]
        public async Task SigninApp()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password))
                {
                    UserModel userModel = await userServices.Login(Email, Password);

                    if (userModel != null)
                    {
                        if (Preferences.ContainsKey(nameof(App._user)))
                        {
                            Preferences.Remove(nameof(App._user));
                        }

                        string userDetails = JsonConvert.SerializeObject(userModel);

                        Preferences.Set(nameof(App._user), userDetails);

                        App._user = userModel;
                        App._account = userModel.Account;
                        Email = "";
                        Password = "";
                        await Shell.Current.GoToAsync($"//{nameof(HomePage)}");
                    }
                    else
                    {
                        await Shell.Current.DisplayAlert("Thông báo", "Tên tài khoản hoặc mật khẩu không đúng", "OK");
                        return;
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlert("Lỗi", "Vui lòng nhập đầy đủ thông tin", "OK");
                    return;
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", "Đăng nhập không thành công" + ex.Message, "OK");
                return;
            }
        }

        [RelayCommand]
        public async Task GotoSignupPage()
        {
            await Shell.Current.GoToAsync($"//{nameof(SignupPage)}");
        }

        [RelayCommand]
        public async Task GotoForgotPassPage()
        {
            await Shell.Current.GoToAsync($"//{nameof(ForgotPassPage)}");
        }
    }
}
