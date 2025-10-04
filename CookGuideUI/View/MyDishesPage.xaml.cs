using CookGuideUI.Model;
using CookGuideUI.ViewModel;

namespace CookGuideUI.View;

public partial class MyDishesPage : ContentPage
{
	public MyDishesPage()
	{
		InitializeComponent();
        BindingContext = new MyDishesViewModel();  
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is MyDishesViewModel viewModel)
        {
             viewModel.LoadData();
        }
    }
}