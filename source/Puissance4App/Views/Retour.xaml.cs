namespace Puissance4App.Views;

public partial class Retour : ContentView
{
	public Retour()
	{
		InitializeComponent();
	}

    private async void OnReturnClicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}
}