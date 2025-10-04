using CookGuideUI.Model;
using CookGuideUI.View;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace CookGuideUI.Services
{
    public partial class UserServices : BaseURL
    {
        public async Task<UserModel> Login(string email, string password)
        {
            try
            {
                var client = new HttpClient();
                string localhostUrl = baseUrl + $"/Users/GetUserAccount/{email}/{password}";
                HttpResponseMessage response = await client.GetAsync(localhostUrl);

                if (response.IsSuccessStatusCode)
                {
                    UserModel user = await response.Content.ReadFromJsonAsync<UserModel>();
                    return await Task.FromResult(user);
                }
                return null;
            }

            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", "Không thể đăng nhập" + ex.Message, "OK");
                return null;
            }
        }
        public async Task Register(UserModel infoObj)
        {
            try
            {
                var client = new HttpClient();

                var jsonContent = new StringContent(JsonConvert.SerializeObject(infoObj), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(baseUrl + "/Users/Register", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    await Shell.Current.DisplayAlert("Thông báo", "Đăng ký thành công", "OK");
                }
                else
                {
                    string responseContent = await response.Content.ReadAsStringAsync();

                    if (responseContent.Contains("Email is exist"))
                    {
                        await Shell.Current.DisplayAlert("Lỗi", "Email đã tồn tại", "OK");
                    }
                    else
                    {
                        await Shell.Current.DisplayAlert("Lỗi", "Không thể đăng ký", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", "Không thể đăng ký" + ex.Message, "OK");
            }
        }

        public async Task UpdateUser(UserModel infoObj)
        {
            try
            {
                var client = new HttpClient();

                var jsonContent = new StringContent(JsonConvert.SerializeObject(infoObj), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(baseUrl + "/Users/UpdateUsers", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    await Shell.Current.DisplayAlert("Thông báo", "Cập nhật thông tin thành công", "OK");
                }
                else
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    await Shell.Current.DisplayAlert("Lỗi", responseContent, "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", "Lỗi khi cập nhật thông tin" + ex.Message, "OK");
            }

        }

		public async Task SendOTP(string email, string otp)
		{
			try
			{
				string fromMail = "hetyty123@gmail.com";
				string fromPassword = "uuwmrezrinewfegv";

				MailMessage msg = new MailMessage();

				msg.From = new MailAddress(fromMail);
				msg.Subject = "Mã OTP xác nhận";
				msg.To.Add(new MailAddress($"{email}"));
				msg.Body = $"<html><body> {otp} </body></html>";

				msg.IsBodyHtml = true;

				var smtpClient = new SmtpClient("smtp.gmail.com")
				{
					Port = 587,
					Credentials = new NetworkCredential(fromMail, fromPassword),
					EnableSsl = true,
				};

				var client = new HttpClient();
				string localhostUrl = baseUrl + $"/Users/IsAccountExist";

				var jsonContent = new StringContent(JsonConvert.SerializeObject(email), Encoding.UTF8, "application/json");

				HttpResponseMessage response = await client.PostAsync(localhostUrl, jsonContent); // Sử dụng đúng cú pháp của PostAsync

				if (response.IsSuccessStatusCode)
				{
					smtpClient.Send(msg);
					await Shell.Current.DisplayAlert("Thông báo", "Đã gửi mã", "OK");
				}
				else
				{
					string responseContent = await response.Content.ReadAsStringAsync();

					if (responseContent.Contains("Không tìm thấy tài khoản."))
					{
						await Shell.Current.DisplayAlert("Lỗi", "Email ko tồn tại", "OK");
					}
					else
					{
						await Shell.Current.DisplayAlert("Lỗi", responseContent.ToString(), "OK");
					}
				}

			}
			catch (Exception ex)
			{
				await Shell.Current.DisplayAlert("Lỗi", "Không thể gửi mã " + ex.Message, "OK");
			}

		}
        
        public async Task ChangePass(string email, string password)
		{
			try
			{
				var client = new HttpClient();

				var requestData = new Dictionary<string, string>
				{
					{ "email", email },
					{ "password", password }
				};

				var jsonContent = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");

				HttpResponseMessage response = await client.PostAsync(baseUrl + "/Users/ChangePass", jsonContent);

				if (response.IsSuccessStatusCode)
				{
					await Shell.Current.DisplayAlert("Thông báo", "Đổi mật khẩu thành công", "OK");
				}
				else
				{
					string responseContent = await response.Content.ReadAsStringAsync();

					if (responseContent.Contains("Không tìm thấy tài khoản."))
					{
						await Shell.Current.DisplayAlert("Lỗi", "Tài khoản không tồn tại", "OK");
					}
					else
					{
						await Shell.Current.DisplayAlert("Lỗi", "Không thể thay đổi mật khẩu" + responseContent, "OK");
					}
				}
			}
			catch (Exception ex)
			{
				await Shell.Current.DisplayAlert("Lỗi", "Không thể đổi mật khẩu" + ex.Message, "OK");
			}
		}
	}
}
