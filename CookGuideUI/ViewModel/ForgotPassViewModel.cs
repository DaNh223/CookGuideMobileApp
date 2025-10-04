using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookGuideUI.Services;
using CookGuideUI.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CookGuideUI.ViewModel
{
    public partial class ForgotPassViewModel : ObservableObject
    {
		[ObservableProperty]
		private string _email = "";

		[ObservableProperty]
		private string _password = "";

		[ObservableProperty]
		private string _confirmpassword = "";

		[ObservableProperty]
		private string _otp = "";

		private string otpCode = string.Empty;

		public UserServices userServices { get; set; }

		public ForgotPassViewModel()
		{
			userServices = new UserServices();
		}


		[RelayCommand]
		public async Task GotoSigninPage()
		{
			await Shell.Current.GoToAsync($"//{nameof(SigninPage)}");
		}


		[RelayCommand]
		public async Task SendOTP()
		{
			try
			{
				Random rand = new Random();
				int randomNumber = rand.Next(10000);
				otpCode = randomNumber.ToString("D4");
				//otpCode = "1234";
				string userEmail = Email;
				await userServices.SendOTP(userEmail, otpCode);
			}
			catch (Exception ex)
			{	
				await Shell.Current.DisplayAlert("Thông báo", ex.Message, "OK");
			}

		}

		[RelayCommand]
		public async Task ChangePass()
		{
			if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(Confirmpassword) || string.IsNullOrEmpty(Otp))
			{
				await Shell.Current.DisplayAlert("Thông báo", "Vui lòng nhập đầy đủ thông tin", "OK");
			}
			else if (Password != Confirmpassword)
			{
				await Shell.Current.DisplayAlert("Thông báo", "Vui lòng nhập mật khẩu giống nhau", "OK");
			}
			else if (Otp != otpCode)
			{
				await Shell.Current.DisplayAlert("Thông báo", "Mã OTP không đúng", "OK");
			}
			else
			{
				await userServices.ChangePass(Email, Password);
				//Email = "";
				//Password = "";
				//Confirmpassword = "";
				otpCode = string.Empty;
				Otp = "";
			}
		}

    }


}
