using Microsoft.Maui.Controls;
using Microsoft.Maui.Essentials;

namespace Tarea_01
{
    public partial class tarea_02Page : ContentPage
    {
        public tarea_02Page()
        {
            InitializeComponent(); 
        }

        private async void OnRevisarFotosTapped(object sender, EventArgs e)
        {
            await Launcher.Default.OpenAsync("https://www.freepik.es/fotos-vectores-gratis/gato-gracioso");
        }

        private async void OnRevisarDriveTapped(object sender, EventArgs e)
        {
            await Launcher.Default.OpenAsync("https://www.tiktok.com/@elgatobruschis/video/7487661306938428703");
        }

        private async void OnRevisarCorreosTapped(object sender, EventArgs e)
        {
            await Launcher.Default.OpenAsync("https://www.shutterstock.com/es/image-photo/cute-cat-myopia-glasses-squinting-close-724072660");
        }
    }
}