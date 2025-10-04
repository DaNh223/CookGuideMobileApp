using CookGuideUI.Model;
using Newtonsoft.Json;
using System.Text;

namespace CookGuideUI.Services
{
    public partial class AccountServices : BaseURL
    {
        public async Task ChangePassAccount(AccountModel infoObj)
        {
            try
            {
                var client = new HttpClient();

                var jsonContent = new StringContent(JsonConvert.SerializeObject(infoObj), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(baseUrl + "/Accounts/UpdateAccount", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    await Shell.Current.DisplayAlert("Thông báo", "Đổi mật khẩu thành công", "OK");
                    App._account.Password = infoObj.Password;
                    
                }
                else
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    await Shell.Current.DisplayAlert("Lỗi", responseContent, "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", "Lỗi khi đổi mật khẩu" + ex.Message, "OK");
            }
            
        }

    }
}
