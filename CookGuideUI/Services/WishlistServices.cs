using CookGuideUI.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CookGuideUI.Services
{
    public partial class WishlistServices : BaseURL
    {
        public async Task<List<DishesModel>> GetWishList(int idUser)
        {
            try
            {
                List<DishesModel> dishesList = new List<DishesModel>();
                string fullUrl = baseUrl + $"/Wishlist/GetByIdUser/{idUser}";

                HttpClient httpClient = new HttpClient();

                httpClient.BaseAddress = new Uri(fullUrl);
                httpClient.Timeout = TimeSpan.FromSeconds(40);

                HttpResponseMessage httpResponseMessage = await httpClient.GetAsync("");


                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string contentResponse = await httpResponseMessage.Content.ReadAsStringAsync();
                    dishesList = JsonConvert.DeserializeObject<List<DishesModel>>(contentResponse);
                }

                return await Task.FromResult(dishesList);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", ex.ToString(), "OK");
                return null;
            }
        }

        public async Task<int> CheckDishesWishlist(int idUser, int idDishes)
        {
            try
            {
                string fullUrl = baseUrl + $"/Wishlist/GetDishesWishlist/{idUser}/{idDishes}";
                int countResult = 0;
                HttpClient httpClient = new HttpClient();

                httpClient.BaseAddress = new Uri(fullUrl);
                httpClient.Timeout = TimeSpan.FromSeconds(40);

                HttpResponseMessage httpResponseMessage = await httpClient.GetAsync("");


                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string contentResponse = await httpResponseMessage.Content.ReadAsStringAsync();
                    countResult = JsonConvert.DeserializeObject<int>(contentResponse);
                }
                return countResult;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", ex.ToString(), "OK");
                return -1;
            }
        }

        public async Task AddToWishlist(WishlistModel infoObj)
        {
            try
            {
                var client = new HttpClient();

                var jsonContent = new StringContent(JsonConvert.SerializeObject(infoObj), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(baseUrl + "/Wishlist/AddToWishlist", jsonContent);


                if (response.IsSuccessStatusCode)
                {
                    await Shell.Current.DisplayAlert("Thông báo", "Thêm vào danh sách yêu tích thành công", "OK");
                }
                else
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    await Shell.Current.DisplayAlert("Lỗi", responseContent, "OK");
                }               

            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", ex.ToString(), "OK");
            }
        }
        public async Task RemoveToWishlist(WishlistModel infoObj)
        {
            try
            {
                var client = new HttpClient();

                var jsonContent = new StringContent(JsonConvert.SerializeObject(infoObj), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(baseUrl + "/Wishlist/RemoveToWishlist", jsonContent);


                if (response.IsSuccessStatusCode)
                {
                    await Shell.Current.DisplayAlert("Thông báo", "Xóa khỏi danh sách yêu tích thành công", "OK");
                }
                else                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    await Shell.Current.DisplayAlert("Lỗi", responseContent, "OK");
                }

            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", ex.ToString(), "OK");
            }
        }

    }
}
