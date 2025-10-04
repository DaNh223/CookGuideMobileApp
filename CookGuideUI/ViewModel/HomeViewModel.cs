using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookGuideUI.Model;
using CookGuideUI.Services;
using CookGuideUI.View;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Windows.Input;


namespace CookGuideUI.ViewModel
{
    public partial class HomeViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<DishesModel> dishes = new ObservableCollection<DishesModel>();

        [ObservableProperty]
        private ObservableCollection<string> material = new ObservableCollection<string>();

        [ObservableProperty]
        private DishesModel selectDishes = new DishesModel();

        readonly DishesServices dishesServices = new DishesServices();

        public HomeViewModel()
        {
            material = new ObservableCollection<string>
            {
                "Sữa", "Thịt bò", "Cải", "Cá", "Đậu hủ", "Ớt", "Dưa leo", "Thịt gà", "Mực", "Bơ", "Rau muống"
            };
        }

        public async void LoadData()
        {
            try
            {
                List<DishesModel> dishesList = await dishesServices.GetAllDishes();


                if (dishesList != null)
                {
                    Dishes.Clear();
                    foreach (DishesModel item in dishesList)
                    {
                        Dishes.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", ex.ToString(), "OK");
            }
        }

        private string selectMaterial;
        private string previousMaterial;
        public string SelectMaterial
        {
            get { return selectMaterial; }
            set
            {
                if (previousMaterial != selectMaterial && selectMaterial != "NONE")
                    previousMaterial = selectMaterial;
                selectMaterial = value;
                OnPropertyChanged(nameof(SelectMaterial));
            }
        }

        [RelayCommand]
        public async void SelectedMaterial()
        {
            if (previousMaterial == SelectMaterial)
            {
                LoadData();
                SelectMaterial = "NONE";
                return;
            }
            if (SelectMaterial != "NONE")
            {
                SearchDataByMaterial();
                SelectMaterial = "NONE";
            }
        }

        [RelayCommand]
        public async void GotoDishesDetailPage()
        {
            if (SelectDishes.NameDishes != "NONE")
            {
                if (Preferences.ContainsKey(nameof(App._dishes)))
                {
                    Preferences.Remove(nameof(App._dishes));
                }
                string disheDetails = JsonConvert.SerializeObject(SelectDishes);
                Preferences.Set(nameof(App._dishes), disheDetails);

                App._dishes = SelectDishes;
                App._previousPage = nameof(HomePage);
                await Shell.Current.GoToAsync($"//{nameof(DishesDetailPage)}");
                SelectDishes = new DishesModel
                {
                    NameDishes = "NONE",
                    Image = "NONE"
                };
            }

        }

       

        private string _nameSearch;

        public string NameSearch
        {
            get { return _nameSearch; }
            set
            {
                if (_nameSearch != value)
                {
                    _nameSearch = value;

                    if (_nameSearch == "")
                    {
                        LoadData();
                    }
                    else
                    {
                        SearchDataByName();
                    }
                }

            }
        }

        public async void SearchDataByName()
        {
            try
            {
                List<DishesModel> dishesListSearch = await dishesServices.GetDishesByName(NameSearch);

                if (dishesListSearch != null)
                {
                    Dishes.Clear();
                    foreach (DishesModel item in dishesListSearch)
                    {
                        Dishes.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", ex.ToString(), "OK");
            }
        }

        public async void SearchDataByMaterial()
        {
            try
            {
                List<DishesModel> dishesListSearch = await dishesServices.GetByMaterialDishes(SelectMaterial);

                if (dishesListSearch != null)
                {
                    Dishes.Clear();
                    foreach (DishesModel item in dishesListSearch)
                    {
                        Dishes.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Lỗi", ex.ToString(), "OK");
            }
        }


    }
}
