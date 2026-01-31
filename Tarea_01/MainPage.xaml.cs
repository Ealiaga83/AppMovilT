namespace Tarea_01
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnTarea01Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new tarea_01Page());
        }

        private async void OnTarea02Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new tarea_02Page());
        }

        private async void OnTarea03Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new tarea_03Page());
        }
    }
}
