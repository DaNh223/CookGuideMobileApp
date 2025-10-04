using CookGuideUI.ViewModel;

namespace CookGuideUI.View;

public partial class SignupPage : ContentPage
{
	public SignupPage()
	{
		InitializeComponent();
		BindingContext = new SignupViewModel();
	}
}