using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookGuideUI.Model;
using CookGuideUI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;
using Microsoft.Maui.Storage;
using System.IO;
using System.Xml.Linq;

namespace CookGuideUI.ViewModel
{
    public partial class DishesAddViewModel : ObservableObject
    {
        [ObservableProperty]
        private string imagePath = "takephoto.jpg";

        [ObservableProperty]
        private string nameDishes = "";

        [ObservableProperty]
        private string material = "";

        [ObservableProperty]
        private string steps = "";

        [ObservableProperty]
        private FileResult fileImage;

        readonly DishesServices dishesServices = new DishesServices();


        [RelayCommand]
        public async void AddDishes()
        {

            if (FileImage?.FullPath == null || ImagePath == "takephoto.jpg")
            {
                await Shell.Current.DisplayAlert("Thông báo", "Vui lòng chọn ảnh", "OK");
                return;
            }
            if (string.IsNullOrEmpty(NameDishes) || string.IsNullOrEmpty(Material) || string.IsNullOrEmpty(Steps))
            {
                await Shell.Current.DisplayAlert("Thông báo", "Vui lòng nhập đầy đủ thông tin", "OK");
                return;
            }
            string imageAPI = "";
            string fileName = Path.GetFileName(FileImage.FullPath);
            using (Stream sourceStream = await FileImage.OpenReadAsync())
            {
                byte[] fileBytes;
                using (var memoryStream = new MemoryStream())
                {
                    await sourceStream.CopyToAsync(memoryStream);
                    fileBytes = memoryStream.ToArray();
                }

                IFormFile formFile = new FormFile(new MemoryStream(fileBytes), 0, fileBytes.Length, null, fileName);
                imageAPI = await dishesServices.UploadImage(formFile);
            }

            if (imageAPI == "")
            {
                await Shell.Current.DisplayAlert("Thông báo", "Đăng tải hình ảnh thất bại", "OK");
                return;
            }

            if (App._user != null)
            {
                DishesModel dishesModel = new DishesModel
                {
                    NameDishes = NameDishes,
                    Materials = Material.Replace("\n", @"&#10;&#10;"),
                    Steps = Steps.Replace("\n", @"&#10;&#10;"),
                    Image = imageAPI,
                    IDUser = App._user.IDUser
                };

                await dishesServices.AddDishes(dishesModel);
            }
        }

        public void ReloadPage()
        {
            ImagePath = "takephoto.jpg";
            NameDishes = "";
            Material = "";
            Steps = "";
        }


        [RelayCommand]
        public async void GetImage()
        {
            try
            {
                FileImage = await MediaPicker.Default.PickPhotoAsync();
                if (FileImage?.FullPath != null)
                {
                    string extension = Path.GetExtension(FileImage.FullPath).ToLowerInvariant();
                    if (extension == ".jpg" || extension == ".png" || extension == ".jpeg")
                    {
                        string fileName = $"{FileImage.FileName}";
                        string localFilePath = Path.Combine(FileSystem.CacheDirectory, fileName);
                        using (Stream sourceStream = await FileImage.OpenReadAsync())
                        {
                            using (FileStream localFileStream = File.OpenWrite(localFilePath))
                            {
                                await sourceStream.CopyToAsync(localFileStream);
                                ImagePath = localFilePath;
                            }
                        }
                    }
                    else
                    {
                        await Shell.Current.DisplayAlert("Thông báo", "Vui lòng chọn ảnh định dạng JPG, JPEG, PNG!", "OK");
                    }

                }
            }
            catch (Exception)
            {
                await Shell.Current.DisplayAlert("Lỗi", "Lỗi khi lấy ảnh", "OK");
            }
        }

    }
}
