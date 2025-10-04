using CookGuideUI.Model;
using CookGuideUI.ViewModel;

namespace CookGuideUI.View;

public partial class WishListPage : ContentPage
{
	public WishListPage()
	{
		InitializeComponent();

        BindingContext = new WishListViewModel();        
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is WishListViewModel viewModel)
        {
            viewModel.LoadData();
        }
    }
}