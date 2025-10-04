using CookGuideUI.Model;
using CookGuideUI.ViewModel;

namespace CookGuideUI.View;

public partial class DishesDetailPage : ContentPage
{
    public DishesDetailPage()
    {
        InitializeComponent();
        BindingContext = new DishesDetailViewModel();

    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is DishesDetailViewModel viewModel)
        {
            Task.Run(() => viewModel.LoadData());
        }
    }
}