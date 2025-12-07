using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ModelPuissance4;

namespace Puissance4App.Pages;

public partial class SelectPseudoEtIA : ContentPage, INotifyPropertyChanged
{
    /// <summary>
    /// Pseudo de joueur 1
    /// </summary>
	public string Pseudo1 { get; set; }

    /// <summary>
    /// Joueur 1
    /// </summary>
    public Player Human1 { get; set; }

    /// <summary>
    /// Joueur 2
    /// </summary>
    public Player Player2 { get; set; }

    /// <summary>
    /// niveau maximum de l'IA
    /// </summary>
    private const int MaxAILevel = 3;

    private int lvAI = 1;
    /// <summary>
    /// Niveau de l'IA choisis par l'utilisateur
    /// </summary>
	public int LvAI
	{
		get => lvAI;
		set
		{
			lvAI = value;
            OnPropertyChanged();
		}
	}

    /// <summary>
    /// Règles à utiliser
    /// </summary>
    public IRules Rules { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    void OnPropertyChanged([CallerMemberName] string propertyName = "")
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /// <summary>
    /// Image utilisé par le joueur 1.
    /// </summary>
    public string SelectedCharacter1 { get; set; } = "allan.png";

    /// <summary>
    /// Image utilisé par le joueur 1.
    /// </summary>
    public string SelectedCharacter2 { get; set; } = "ia.png";

    /// <summary>
    /// Créer la page du paramétrage de la partie.
    /// </summary>
    /// <param name="rules">Règles à utiliser</param>
    public SelectPseudoEtIA(IRules rules)
    {
        Rules = rules;
        InitializeComponent();
        BindingContext = this;
        ImagePlayer1.Source = SelectedCharacter1;
        ImagePlayer2.Source = SelectedCharacter2;
    }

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

    /// <summary>
    /// Diminue le niveau de l'IA lorsque le joueur clique sur le bouton pour diminuer son niveau
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void LowerLevelClicked(object sender, EventArgs e)
    {
        if(LvAI == 1) return;
        LvAI--;
    }

    /// <summary>
    /// Augemente le niveau de l'IA lorsque le joueur clique sur le bouton pour augementer son niveau
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void UpperLevelClicked(object sender, EventArgs e)
    {
        if (LvAI == MaxAILevel) return;
        LvAI++;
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
		if(Pseudo1 == null || Pseudo1 == string.Empty )
			return;
        Human1 = new Human(Pseudo1);
        if (SelectedCharacter1 != null && SelectedCharacter1 != string.Empty)
        {
            Human1.OtherInfo["Image"] = SelectedCharacter1;
        }
        switch (LvAI)
        {
            case 1:
                Player2 = new EasyIA();
                break;
            case 2:
                Player2 = new MediumIA();
                break;
            case 3:
                Player2 = new HardIA();
                break;
        }
        if (SelectedCharacter2 != null && SelectedCharacter2 != string.Empty)
        {
            Player2.OtherInfo["Image"] = SelectedCharacter2;
        }
        await Navigation.PushAsync(new GrilleJeu(Rules, Human1, Player2));
        // initialisation de game et navigation sur GrilleJeu
    }
}