using Microsoft.Maui.Controls;

namespace TrivialGeo
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCapitalesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CapitalesPage());
        }

        private async void OnPaisesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PaisesPage());
        }
    }
}

