using OpdrachtMauiKerstLijstje.ViewModels;

namespace OpdrachtMauiKerstLijstje
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainViewModel();
        }
    }
}
