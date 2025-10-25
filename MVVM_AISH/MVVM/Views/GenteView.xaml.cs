using MVVM_AISH.MVVM.ViewModels;

namespace MVVM_AISH.MVVM.Views;

public partial class GenteView : ContentPage
{
	public GenteView()
	{
		InitializeComponent();
        BindingContext = new GenteViewModels();
    }
}