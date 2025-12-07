using System.Threading.Tasks;

namespace Puissance4App.Pages;

public partial class PageDebut : ContentPage
{
    /// <summary>
    /// Créer la page de choix de partie
    /// </summary>
    public PageDebut()
	{
		InitializeComponent();
	}

    /// <summary>
    /// Quand le l'utilisateur clique sur le bouton lancer.
    /// Affiche la page principale
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void OnStartClicked(object sender, EventArgs e)
    {
		await Navigation.PushAsync(new HomePage());
    }
}