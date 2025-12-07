using System.Threading.Tasks;
using ModelPuissance4;

namespace Puissance4App.Pages;

public partial class SelectGameMode : ContentPage
{
    /// <summary>
    /// Créer la page de choix de mode de jeu.
    /// </summary>
    public SelectGameMode()
	{
		InitializeComponent();
	}


    /// <summary>
    /// Dans le cas où le bouton de jouer une parti en mode normal avec un bot est cliqué
    /// Initialise les règles correspondantes, et affiche la page de paramétrage de la partie avec bot.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void NormalWithBotClicked(object sender, EventArgs e)
    {
		await Navigation.PushAsync(new SelectPseudoEtIA(new RegularRules(Piece.Player1)));
    }

    /// <summary>
    /// Dans le cas où le bouton de jouer une parti en mode normal humain contre humain est cliqué
    /// Initialise les règles correspondantes, et affiche la page de paramétrage de la partie humain contre humain.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void NormalWithPlayerClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SelectPseudo(new RegularRules(Piece.Player1)));
    }

    /// <summary>
    /// Dans le cas où le bouton de jouer une parti en mode évolution avec un bot est cliqué
    /// Initialise les règles correspondantes, et affiche la page de paramétrage de la partie avec bot.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void EvoWithBotClicked(object sender, EventArgs e)
    {
		await Navigation.PushAsync(new SelectPseudoEtIA(new EvolutionRules(Piece.Player1)));
    }

    /// <summary>
    /// Dans le cas où le bouton de jouer une parti en mode évolution humain contre humain est cliqué
    /// Initialise les règles correspondantes, et affiche la page de paramétrage de la partie humain contre humain.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void EvoWithPlayerClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SelectPseudo(new EvolutionRules(Piece.Player1)));
    }


}