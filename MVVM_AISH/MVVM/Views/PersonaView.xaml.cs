using MVVM_AISH.MVVM.ViewModels;

namespace MVVM_AISH.MVVM.Views;

public partial class PersonaView : ContentPage
{
	public PersonaView()
	{
		InitializeComponent();
        BindingContext = new PersonaViewModels();
    }
}