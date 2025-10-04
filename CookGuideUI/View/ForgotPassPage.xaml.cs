using CookGuideUI.ViewModel;

namespace CookGuideUI.View;

public partial class ForgotPassPage : ContentPage
{
	public ForgotPassPage()
	{
		InitializeComponent();
		BindingContext = new ForgotPassViewModel();
	}
}