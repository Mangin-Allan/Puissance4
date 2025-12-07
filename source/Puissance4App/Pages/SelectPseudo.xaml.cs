namespace Puissance4App.Pages;

using System.ComponentModel;
using System.Diagnostics;
using ModelPuissance4;


public partial class SelectPseudo : ContentPage, INotifyPropertyChanged
{
    /// <summary>
    /// Pseudo de joueur 1
    /// </summary>
	public string Pseudo1 { get; set; }

    /// <summary>
    /// Pseudo de joueur 1
    /// </summary>
	public string Pseudo2 { get; set; }

    /// <summary>
    /// Joueur 1
    /// </summary>
    public Player Human1 { get; set; }

    /// <summary>
    /// Joueur 2
    /// </summary>
    public Player Human2 { get; set; }

    /// <summary>
    /// Règles à utiliser
    /// </summary>
    public IRules Rules { get; }

    /// <summary>
    /// Créer la page du paramétrage de la partie.
    /// </summary>
    /// <param name="rules">Règles à utiliser</param>
    public SelectPseudo(IRules rules)
	{
        Rules = rules;
        InitializeComponent();
        BindingContext = this;
        ImagePlayer1.Source = SelectedCharacter1;
        ImagePlayer2.Source = SelectedCharacter2;
    }

    /// <summary>
    /// Acctivé lorque le joueur clique sur le bouton lancer la partie.
    /// Vérifie que les paramètres sont correct et lance la partie.
    /// Lance la partie en instanciant les joueurs.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void PlayClicked(object sender, EventArgs e)
    {
		if(Pseudo1 == null || Pseudo1 == string.Empty || Pseudo2 == null || Pseudo2 == string.Empty)
			return;
        Human1 = new Human(Pseudo1);
        if (SelectedCharacter1 != null && SelectedCharacter1 != string.Empty)
        {
            Human1.OtherInfo["Image"] = SelectedCharacter1;
        }
        Human2 = new Human(Pseudo2);
        if (SelectedCharacter2 != null && SelectedCharacter2 != string.Empty)
        {
            Human2.OtherInfo["Image"] = SelectedCharacter2;
        }
        await Navigation.PushAsync(new GrilleJeu(Rules, Human1, Human2));


        
    }

    /// <summary>
    /// Image utilisé par le joueur 1.
    /// </summary>
    public string SelectedCharacter1 { get; set; } = "allan.png";

    /// <summary>
    /// Image utilisé par le joueur 1.
    /// </summary>
    public string SelectedCharacter2 { get; set; } = "avatarfeminin.png";



    /// <summary>
    /// Affiche la page de séléction de l'image pour le joueur 1 lorque que l'utilisateur clique sur le bouton le la séléctionner
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void ChangeCharacter1Clicked(object sender, EventArgs e)
    {
        var selectCharacterPage = new SelectCharacter();

        selectCharacterPage.CharacterSelected += (s, characterImage) =>
        {
            SelectedCharacter1 = characterImage;
            ImagePlayer1.Source = SelectedCharacter1;
        };

        await Navigation.PushAsync(selectCharacterPage);
    }

    /// <summary>
    /// Affiche la page de séléction de l'image pour le joueur 2 lorque que l'utilisateur clique sur le bouton le la séléctionner
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void ChangeCharacter2Clicked(object sender, EventArgs e)
    {
        var selectCharacterPage = new SelectCharacter();

        selectCharacterPage.CharacterSelected += (s, characterImage) =>
        {
            SelectedCharacter2 = characterImage;
            ImagePlayer2.Source = SelectedCharacter2;
        };

        await Navigation.PushAsync(selectCharacterPage);
    }

}