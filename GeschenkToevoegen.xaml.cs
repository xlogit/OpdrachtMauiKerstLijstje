using OpdrachtMauiKerstLijstje.ViewModels;

namespace OpdrachtMauiKerstLijstje;

public partial class GeschenkToevoegen : ContentPage
{
	public GeschenkToevoegen()
	{
		InitializeComponent();
		BindingContext = new GeschenkToevoegenViewModel();
	}
}