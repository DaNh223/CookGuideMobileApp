using CookGuideUI.ViewModel;

namespace CookGuideUI.View;

public partial class UpdateInfoPage : ContentPage
{
	public UpdateInfoPage()
	{
		InitializeComponent();
        BindingContext = new UpdateInfoViewModel();

    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is UpdateInfoViewModel viewModel)
        {
            viewModel.ReloadPage();
        }
    }
}