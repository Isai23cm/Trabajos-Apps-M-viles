using MVVM_AISH.MVVM.ViewModels;
namespace MVVM_AISH.MVVM.Views;

public partial class ComandosView : ContentPage
{
	public ComandosView()
	{
		InitializeComponent();
		BindingContext = new ComandosViewModel();
	}
}