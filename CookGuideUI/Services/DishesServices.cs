using CookGuideUI.Model;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Text;

namespace CookGuideUI.Services
{
    public class DishesServices : BaseURL
    {
        public async Task<List<DishesModel>> GetAllDishes()
        {
			try
			{
				List<DishesModel> dishesList = new List<DishesModel>();
				string fullUrl = baseUrl + "/Dishes/GetAll";

				HttpClient httpClient = new HttpClient();

				httpClient.BaseAddress = new Uri(fullUrl);
				httpClient.Timeout = TimeSpan.FromSeconds(40);

				HttpResponseMessage httpResponseMessage = await httpClient.GetAsync("");


				if (httpResponseMessage.IsSuccessStatusCode)
				{
					string contentResponse = await httpResponseMessage.Content.ReadAsStringAsync();
					dishesList = JsonConvert.DeserializeObject<List<DishesModel>>(contentResponse);
					return await Task.FromResult(dishesList);
				}
				return null;
			}
			catch (Exception ex)
			{
				await Shell.Current.DisplayAlert("Lỗi", ex.ToString(), "OK");
				return null;
			}
		}

        public async Task<List<DishesModel>> GetDishesByIdUser(int _idUser)
        {
            try
            {
                List<DishesModel> dishesList = new List<DishesModel>();
                string fullUrl = baseUrl + $"/Dishes/GetByIdUser/{_idUser}";

                HttpClient httpClient = new HttpClient();

                httpClient.BaseAddress = new Uri(fullUrl);
                //httpClient.Timeout = TimeSpan.FromSeconds(40);

                HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(httpClient.BaseAddress);


                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string contentResponse = await httpResponseMessage.Content.ReadAsStringAsync();
                    dishesList = JsonConvert.DeserializeObject<List<DishesModel>>(contentResponse);
                    return await Task.FromResult(dishesList);
                }
                return null;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", ex.ToString(), "OK");
                return null;
            }
        }

        public async Task<List<DishesModel>> GetDishesByName(string nameSearch)
        {
            try
            {
                List<DishesModel> dishesList = new List<DishesModel>();
                string fullUrl = baseUrl + $"/Dishes/GetByNameDishes/{nameSearch}";

                HttpClient httpClient = new HttpClient();

                httpClient.BaseAddress = new Uri(fullUrl);
                //httpClient.Timeout = TimeSpan.FromSeconds(40);

                HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(httpClient.BaseAddress);


                if (httpResponseMessage.IsSuccessStatusCode)
                {
                    string contentResponse = await httpResponseMessage.Content.ReadAsStringAsync();
                    dishesList = JsonConvert.DeserializeObject<List<DishesModel>>(contentResponse);
                    return await Task.FromResult(dishesList);
                }
                return null;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", ex.ToString(), "OK");
                return null;
            }
        }

        public async Task<List<DishesModel>> GetByMaterialDishes(string nameSearch)
        {
            try
            {
                List<DishesModel> dishesList = new List<DishesModel>();
                string fullUrl = baseUrl + $"/Dishes/GetByMaterialDishes/{nameSearch}";

                HttpClient httpClient = new HttpClient();

                httpClient.BaseAddress = new Uri(fullUrl);
                //httpClient.Timeout = TimeSpan.FromSeconds(40);

                HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(httpClient.BaseAddress);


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

        public async Task<string> UploadImage(IFormFile file)
        {
            try
            {
                string uploadApiUrl = baseUrl + "/Dishes/UploadImage";

                HttpClient httpClient = new HttpClient();

                byte[] fileBytes;
                using (var ms = new MemoryStream())
                {
                    await file.CopyToAsync(ms);
                    fileBytes = ms.ToArray();
                }

                MultipartFormDataContent formData = new MultipartFormDataContent();
                formData.Add(new ByteArrayContent(fileBytes), "imageFile", file.FileName);

                HttpResponseMessage response = await httpClient.PostAsync(uploadApiUrl, formData);

                if (response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();                    
                    return responseContent;
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", ex.Message, "OK");
                return "";
            }
        }

        public async Task AddDishes(DishesModel infoObj)
        {
            try
            {
                var client = new HttpClient();

                var jsonContent = new StringContent(JsonConvert.SerializeObject(infoObj), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(baseUrl + "/Dishes/AddDishes", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    await Shell.Current.DisplayAlert("Thông báo", "Đăng sản phẩm thành công", "OK");
                }
                else
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    await Shell.Current.DisplayAlert("Lỗi", responseContent, "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", "Lỗi khi đăng sản phẩm" + ex.Message, "OK");
            }
        }

    }
}
