using CookGuideUI.ViewModel;

namespace CookGuideUI.View;

public partial class SigninPage : ContentPage
{
	public SigninPage()
	{
		InitializeComponent();
		BindingContext = new SigninViewModel();
	}
}