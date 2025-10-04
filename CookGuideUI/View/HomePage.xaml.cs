using CookGuideUI.Model;
using CookGuideUI.ViewModel;

namespace CookGuideUI.View;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
        BindingContext = new HomeViewModel();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is HomeViewModel viewModel)
        {
            Task.Run(() => viewModel.LoadData());
        }
    }
}