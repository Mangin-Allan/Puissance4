using ModelPuissance4;

namespace Puissance4App.Pages;

public partial class PageChoixPartie : ContentPage
{
    /// <summary>
    /// Fait référance vers le puissance4manager global.
    /// </summary>
    public Puissance4Manager? Pm => (App.Current as App)?.Pm;

    /// <summary>
    /// Créer la page de choix de partie
    /// </summary>
    public PageChoixPartie()
	{
		InitializeComponent();
	}

    /// <summary>
    /// Quand le l'utilisateur clique sur le bouton nouvelle partie.
    /// Affiche la page de choix de mode de jeu.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void OnNewGameClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SelectGameMode());
    }

    /// <summary>
    /// Quand le l'utilisateur clique sur le bouton reprendre la partie.
    /// Affiche la page de grille de jeu et reprends la partie.
    /// Si elle n'existe pas, ne fait rien
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void OnLoadGameClicked(object sender, EventArgs e)
    {
        if (!File.Exists($"{FileSystem.AppDataDirectory}/Game.xml"))
        {
            return;
        }
        await Navigation.PushAsync(new GrilleJeu());
    }
}