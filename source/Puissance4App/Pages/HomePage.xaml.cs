using ModelPuissance4;


namespace Puissance4App.Pages;


public partial class HomePage : ContentPage
{
    /// <summary>
    /// Fait référance vers le puissance4manager global.
    /// </summary>
    public Puissance4Manager? Pm => (App.Current as App)?.Pm;

    /// <summary>
    /// Créer la page principale
    /// </summary>
    public HomePage()
	{
        InitializeComponent();
	}

    /// <summary>
    /// Quand le l'utilisateur clique sur le bouton jouer.
    /// Affiche la page de choix de partie.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void OnGameClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PageChoixPartie());
    }

    /// <summary>
    /// Quand le l'utilisateur clique sur le bouton règles.
    /// Affiche la page des règles.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void OnRulesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Regles());
    }

    /// <summary>
    /// Quand le l'utilisateur clique sur le bouton scores.
    /// Affiche la page des scores.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void OnScoresClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Score());
    }

    /// <summary>
    /// Quand le l'utilisateur clique sur le bouton des crédits.
    /// Affiche la page des crédits.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void OnCreditClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Credit());
    }
}