using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Maui.Animations;
using ModelPuissance4;

namespace Puissance4App.Pages;

public partial class VictoryPage : ContentPage
{
    public Puissance4Manager? Pm => (App.Current as App)?.Pm;

    /// <summary>
    /// Créer la page de fin de jeu
    /// </summary>
    public VictoryPage()
	{
		InitializeComponent();
	}

    /// <summary>
    /// Acctivé lorque le joueur clique sur le bouton rejouer une partie.
    /// Relance une partie avec les même paramètre que la précédante.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void PlayAgainClicked(object sender, EventArgs e)
    {
        Page[] listPage = Navigation.NavigationStack.ToArray();
        for (int i = listPage.Length - 2; i > 1; i--)
        {
            Navigation.RemovePage(listPage[i]);
        }
        await Navigation.PushAsync(new GrilleJeu(Pm.Rules, Pm.Player1, Pm.Player2));
        Navigation.RemovePage(listPage[listPage.Length - 1]);
    }

    /// <summary>
    /// Quand le l'utilisateur clique sur le bouton scores.
    /// Affiche la page des scores.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void ViewScoreClicked(object sender, EventArgs e)
    {
        Page[] listPage = Navigation.NavigationStack.ToArray();
        for (int i = listPage.Length - 2; i > 1; i--) 
        {
            Navigation.RemovePage(listPage[i]);
        }
        
        await Navigation.PushAsync(new Score());
        Navigation.RemovePage(listPage[listPage.Length - 1]);

    }

    /// <summary>
    /// Quand le l'utilisateur clique sur le bouton acceuil.
    /// Affiche la page des principale.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private void HomeClicked(object sender, EventArgs e)
    {
        Page[] listPage = Navigation.NavigationStack.ToArray();
        for (int i = listPage.Length - 2; i > 1; i--)
        {
            Navigation.RemovePage(listPage[i]);
        }
        Navigation.RemovePage(listPage[listPage.Length - 1]);
    }
}