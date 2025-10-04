using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookGuideUI.Model;
using CookGuideUI.Services;
using CookGuideUI.View;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CookGuideUI.ViewModel
{
    public partial class WishListViewModel : ObservableObject
    {
        [RelayCommand]
        public async Task GotoProfilePage()
        {
            await Shell.Current.GoToAsync($"//{nameof(ProfilePage)}");
        }

        [ObservableProperty]
        private ObservableCollection<DishesModel> dishes = new ObservableCollection<DishesModel>();

        [ObservableProperty]
        private DishesModel selectDishes = new DishesModel();

        readonly WishlistServices wishlistServices = new WishlistServices();

        public async void LoadData()
        {
            try
            {
                if (App._user != null)
                {

                    int idUser = (int)App._user.IDUser;
                    List<DishesModel> dishesList = await wishlistServices.GetWishList(idUser);

                    if (dishesList != null)
                    {
                        Dishes.Clear();
                        foreach (DishesModel item in dishesList)
                        {
                            Dishes.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", ex.ToString(), "OK");
            }
        }

        [RelayCommand]
        public async Task GotoDishesDetailPage()
        {
            if (Preferences.ContainsKey(nameof(App._dishes)))
            {
                Preferences.Remove(nameof(App._dishes));
            }
            string disheDetails = JsonConvert.SerializeObject(SelectDishes);
            Preferences.Set(nameof(App._dishes), disheDetails);

            App._dishes = SelectDishes;
            App._previousPage = nameof(WishListPage);
            await Shell.Current.GoToAsync($"//{nameof(DishesDetailPage)}");
        }
    }
}
