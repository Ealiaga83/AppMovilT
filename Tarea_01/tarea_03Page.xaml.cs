namespace Tarea_01;

public partial class tarea_03Page : ContentPage
{
	public tarea_03Page()
	{
		InitializeComponent();
	}

    private async void OnInicioTapped(object sender, EventArgs e)
    {
        await DisplayAlert("Navegación", "Has tocado Inicio", "OK");
    }
}