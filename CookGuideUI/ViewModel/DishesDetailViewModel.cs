using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookGuideUI.Model;
using CookGuideUI.Services;

namespace CookGuideUI.ViewModel
{
    public partial class DishesDetailViewModel : ObservableObject
    {
        [ObservableProperty]
        private DishesModel dishes = new DishesModel();

        [ObservableProperty]
        private bool dishesAdd = true;

        [ObservableProperty]
        private bool dishesRemove = false;

        readonly WishlistServices wishlistServices = new WishlistServices();

        public async Task LoadData()
        {
            try
            {
                if (App._dishes != null)
                {
                    Dishes = App._dishes;
                    Dishes.Steps = Dishes.Steps?.Replace(@"&#10;&#10;", "\n\n");
                    Dishes.Materials = Dishes.Materials?.Replace(@"&#10;&#10;", "\n\n");
                    int idUser = (int)App._user.IDUser, idDishes = (int)Dishes.IDDishes;
                    int result = await wishlistServices.CheckDishesWishlist(idUser, idDishes);
                    if (result > 0)
                    {
                        DishesAdd = false;
                        DishesRemove = true;
                    }
                    else
                    {
                        DishesAdd = true;
                        DishesRemove = false;
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", ex.ToString(), "OK");
            }


        }

        [RelayCommand]
        public async Task GotoPreviousPage()
        {
            await Shell.Current.GoToAsync($"//{App._previousPage}");
        }

        [RelayCommand]
        public async Task AddDisheToList()
        {
            try
            {
                if (App._user != null)
                {
                    var wishlistData = new WishlistModel
                    {
                        IDUser = App._user.IDUser,
                        IDDishes = Dishes.IDDishes
                    };
                    await wishlistServices.AddToWishlist(wishlistData);
                    DishesAdd = false;
                    DishesRemove = true;
                }
            }
            catch (Exception ex)
            {

                await Shell.Current.DisplayAlert("Lỗi", "Lỗi không xác định" + ex.Message, "OK");
                return;
            }

        }

        [RelayCommand]
        public async Task RemoveDisheToList()
        {
            try
            {
                if (App._user != null)
                {
                    var wishlistData = new WishlistModel
                    {
                        IDUser = App._user.IDUser,
                        IDDishes = Dishes.IDDishes
                    };
                    await wishlistServices.RemoveToWishlist(wishlistData);
                    DishesAdd = true;
                    DishesRemove = false;
                }
            }
            catch (Exception ex)
            {

                await Shell.Current.DisplayAlert("Lỗi", "Lỗi không xác định" + ex.Message, "OK");
                return;
            }
            
        }
    }
}
