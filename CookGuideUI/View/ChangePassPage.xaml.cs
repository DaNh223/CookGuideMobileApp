using CookGuideUI.ViewModel;

namespace CookGuideUI.View;

public partial class ChangePassPage : ContentPage
{
	public ChangePassPage()
	{
		InitializeComponent();
        BindingContext = new ChangePassViewModel();

    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ChangePassViewModel viewModel)
        {
            viewModel.ReloadPage();
        }
    }

}