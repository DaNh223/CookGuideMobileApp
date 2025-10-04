using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookGuideUI.Model;
using CookGuideUI.Services;
using CookGuideUI.View;

namespace CookGuideUI.ViewModel
{
    public partial class SignupViewModel : ObservableObject
    {
        [RelayCommand]
        public async Task GotoSiginPage()
        {
            await Shell.Current.GoToAsync($"//{nameof(SigninPage)}");
        }
        [ObservableProperty]
        private string name = "";

        [ObservableProperty]
        private string email = "";

        [ObservableProperty]
        private string password = "";

        [ObservableProperty]
        private string confirmpass = "";

        public UserServices userServices = new UserServices();


        [RelayCommand]
        public async Task Register()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrEmpty(Name))
                {
                    await Shell.Current.DisplayAlert("Thông báo", "Vui lòng nhập đầy đủ thông tin", "OK");
                    return;
                }
                else if (Password.Trim().Length < 8)
                {
                    await Shell.Current.DisplayAlert("Thông báo", "Mật khẩu phải có ít nhất 8 ký tự", "OK");
                    return;
                }
                else if (Password.Trim() != Confirmpass)
                {
                    await Shell.Current.DisplayAlert("Thông báo", "Mật khẩu xác nhận không chính xác", "OK");
                    return;
                }
                else
                {
                    var userInfo = new UserModel
                    {
                        Account = new AccountModel
                        {
                            Email = Email.Trim(),
                            Password = Password.Trim()
                        },
                        Name = Name.Trim()
                    };
                    await userServices.Register(userInfo);                      
                }                
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", "Đăng ký không thành công" + ex.Message, "OK");
                return;
            }
        }
    }
}
