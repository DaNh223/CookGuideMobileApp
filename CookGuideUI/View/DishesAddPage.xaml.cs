using CookGuideUI.ViewModel;

namespace CookGuideUI.View;

public partial class DishesAddPage : ContentPage
{
    public DishesAddPage()
    {
        InitializeComponent();
        BindingContext = new DishesAddViewModel();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is DishesAddViewModel viewModel)
        {
            viewModel.ReloadPage();
        }
    }
}