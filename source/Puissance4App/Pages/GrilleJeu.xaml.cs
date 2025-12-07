using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using ModelPuissance4;
using static ModelPuissance4.Game;


namespace Puissance4App.Pages;





public partial class GrilleJeu : ContentPage, INotifyPropertyChanged
{
    /// <summary>
    /// Pièce permetant se savoir quel est le numéro et la couleur du joueur 1.
    /// </summary>
    public Piece Player1 { get; set; }

    /// <summary>
    /// Pièce permetant se savoir quel est le numéro et la couleur du joueur 2.
    /// </summary>
    public Piece Player2 { get; set; }

    /// <summary>
    /// Permet de stocker la dernière colone choisis.
    /// </summary>
    private int ChoosedColumn { get; set; } = -1;

    /// <summary>
    /// Fait référance vers le puissance4manager global.
    /// </summary>
    public Puissance4Manager? Pm => (App.Current as App)?.Pm;

    /// <summary>
    /// Permet de savoir si l'écran de pause est affiché ou non.
    /// </summary>
    public bool Pause { get; set; } = false;

    public new event PropertyChangedEventHandler? PropertyChanged;
    public void OnPropertyChange([CallerMemberName] string propertyName = "")
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));


    private string winner;
    /// <summary>
    /// Permet l'affichage du gagant de la partie. Utilisé que en fin de partie.
    /// </summary>
    public string Winner
    {
        get => winner;
        set
        {
            if (winner == value) return;
            winner = value;
            OnPropertyChange();
        }
    }

    private int points;
    /// <summary>
    /// Permet l'affichage des points gagné par le vinqueur de la partie. Utilisé que en fin de partie.
    /// </summary>
    public int Points
    {
        get => points;
        set
        {
            if (points == value) return;
            points = value;
            OnPropertyChange();
        }
    }

    /// <summary>
    /// Permet de connaitre quel est l'avatar du joueur 1.
    /// </summary>
    public string Player1Image
    {
        get
        {
            if (Pm.Player1 is Human)
            {
                return Pm.Player1.OtherInfo["Image"] ?? "homme.png";
            }
            return "dotnet_bot.png";
        }
    }

    /// <summary>
    /// Permet de connaitre quel est l'avatar du joueur 2.
    /// </summary>
    public string Player2Image
    {
        get
        {
            if (Pm.Player1 is Human)
            {
                return Pm.Player2.OtherInfo["Image"] ?? "homme.png";
            }
            return "dotnet_bot.png";
        }
    }


    /// <summary>
    /// Permet l'initialisation d'une nouvelle partie, et configure les énènement et délégué néssésaire à son utilisation.
    /// </summary>
    /// <param name="rules">Règles à utiliser pour la partie.</param>
    /// <param name="player1">Joueur n°1</param>
    /// <param name="player2">Joueur n°2</param>
    /// <exception cref="ArgumentNullException">Erreur lié au fait que le puissance4manager n'exixte pas où que la création d'une partie s'est mal passé.</exception>
    public GrilleJeu(IRules rules, Player player1, Player player2)
    {
        InitializeComponent();

        if (Pm == null)
            throw new ArgumentNullException($"Le manager n'est pas initialisé !!! : {nameof(Pm)}");

        Pm.NewGame(player1, player2, rules);

        
        if (Pm.IsFinished == null)
            throw new ArgumentNullException("Le manager n'a aucun partie de chargé !!!");
        if (Pm.IsFinished.Value)
            throw new ArgumentNullException("La partie est déjà terminée !!!");

        if (Pm.Player1 is Human confp1)
            confp1.choosing = OnChoosing;
        if (Pm.Player2 is Human confp2)
            confp2.choosing = OnChoosing;

        Pm.Player1Turn += Player1Turn;
        Pm.Player2Turn += Player2Turn;
        Pm.GameOver += OnGameOver;

        BindingContext = this;

        Pm.StartGame();
    }

    /// <summary>
    /// Permet le chargement et le lancement d'une partie sauvegardé, et configure les énènement et délégué néssésaire à son utilisation.
    /// </summary>
    /// <param name="rules">Règles à utiliser pour la partie.</param>
    /// <param name="player1">Joueur n°1</param>
    /// <param name="player2">Joueur n°2</param>
    /// <exception cref="ArgumentNullException">Erreur lié au fait que le puissance4manager n'exixte pas où que la création d'une partie s'est mal passé.</exception>
    public GrilleJeu()
    {

        if (Pm == null)
            throw new ArgumentNullException($"Le manager n'est pas initialisé !!! : {nameof(Pm)}");

        Pm.LoadGame(FileSystem.AppDataDirectory);

        if (Pm.IsFinished == null)
            throw new ArgumentNullException("Le manager n'a aucun partie de chargé !!!");
        if (Pm.IsFinished.Value)
            throw new ArgumentNullException("La partie est déjà terminée !!!");

        if (Pm.Player1 is Human confp1)
            confp1.choosing = OnChoosing;
        if (Pm.Player2 is Human confp2)
            confp2.choosing = OnChoosing;

        Pm.Player1Turn += Player1Turn;
        Pm.Player2Turn += Player2Turn;
        Pm.GameOver += OnGameOver;

        InitializeComponent();
        BindingContext = this;

        Pm.StartGame();
    }

    /// <summary>
    /// Fonction abonné à gameOver de la partie, se déclanche ne fin de partie.
    /// Enregistre le score et affiche le menu de victoire.
    /// </summary>
    /// <param name="src">Objet source</param>
    /// <param name="args">Argument de l'évenement</param>
    public void OnGameOver(object? src, GameOverEventArgs args)
    {
        Pm.GameOver -= OnGameOver;
        Pm.Player1Turn -= Player1Turn;
        Pm.Player2Turn -= Player2Turn;
        
        VictoryMenu.IsVisible = true;

        if (args.Winner == null || args.Winner.Pseudo == null)
            Winner = "Puissance4Manager";
        else Winner = args.Winner.Pseudo;

        Points = args.Score;
        Pm.ScoreManager.SaveScoreBoard(FileSystem.AppDataDirectory);
        File.Delete($"{FileSystem.AppDataDirectory}/Game.xml");
        Debug.WriteLine($"WINNER : {Winner}");
    }

    /// <summary>
    /// Dans le cas où l'un des bouton de la grille est cliqué.
    /// Regarde la colone dans la quelle est le boutton et l'enregistre pou but d'être utilisé par l'évenement délégué "OnChoosing".
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    public void GridClicked(object sender, EventArgs e)
    {
        if (sender is not Button b)
            return;

        if (b.BindingContext is not Box x)
            return;

        ChoosedColumn = x.PositionY;

        choosingTcs?.TrySetResult(ChoosedColumn);
    }


    private TaskCompletionSource<int>? choosingTcs;

    /// <summary>
    /// Permet de se connecter au délégué in choosing de Human, et lui retoure la colone choisis par l'utilisateur.
    /// Attend que la personne ait cliqué après qu'il a était invoqué.
    /// </summary>
    /// <returns>Colone choisis par l'utilisateur</returns>
    public int OnChoosing()
    {
        ChoosedColumn = -1;
        choosingTcs = new TaskCompletionSource<int>();

        // attendre ici la colonne choisie (clic sur grille)
        int chosen = choosingTcs.Task.Result;  // <-- bloquant mais la tache est complétée au clic

        return chosen;
    }



    /// <summary>
    /// Permet d'afficher au joueur 1 que c'est son tour, ainsi que la pièce qu'il doit jouer.
    /// Se racorde à l'évenement Player1Turn de la partie.
    /// </summary>
    /// <param name="src">Objet source</param>
    /// <param name="args">Argument de l'évenement</param>
    public void Player1Turn(object? src, Player1TurnEventArgs args)
    {
        
        
        Player2 = Piece.Unknown;
        Player1 = args.Piece;
        OnPropertyChange(nameof(Player1));
        OnPropertyChange(nameof(Player2));

        Player1Display.Opacity = 1.0;
        Player2Display.Opacity = 0;
        
    }

    /// <summary>
    /// Permet d'afficher au joueur 2 que c'est son tour, ainsi que la pièce qu'il doit jouer.
    /// Se racorde à l'évenement Player1Turn de la partie.
    /// </summary>
    /// <param name="src">Objet source</param>
    /// <param name="args">Argument de l'évenement</param>
    public void Player2Turn(object? src, Player2TurnEventArgs args)
    {
        

        Player1 = Piece.Unknown;
        Player2 = args.Piece;
        OnPropertyChange(nameof(Player1));
        OnPropertyChange(nameof(Player2));

        // note de cours : a mettre dans le cas où l'on est dans un autre thread ce celui graphique
        //MainThread.BeginInvokeOnMainThread(() =>
        //{
        Player1Display.Opacity = 0;
        Player2Display.Opacity = 1.0;
        //});

    }

    /// <summary>
    /// Accioner lorque l'utilisateur clique sur le bouton de pause.
    /// Met en pause si le menu de pause n'est pas affiché et met en pause la partie, sinon l'enlève et reprend la partie.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private void PauseClicked(object sender, EventArgs e)
    {
        Pm.PauseRemuseGame();
        if (Pause)
        {
            Pause = false;
            PauseMenu.IsVisible = false;
            return;
        }
        Pause = true;
        PauseMenu.IsVisible = true;
    }

    /// <summary>
    /// Accioner lorsque l'utilisateur clique sur le bouton reprendre du menu pause.
    /// Enlève le menu de pause et reprend la pertie.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private void ResumeClicked(object sender, EventArgs e)
    {
        Pm.PauseRemuseGame();
        if (Pause)
        {
            Pause = false;
            PauseMenu.IsVisible = false;
        }
    }

    /// <summary>
    /// Accioner lorsque l'utilisateur clique sur le bouton Règles du menu pause.
    /// Affiche la page des règles
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private async void RulesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Regles());
    }

    /// <summary>
    /// Accioner lorsque l'utilisateur clique sur le bouton Enregister du menu pause.
    /// Enregistre la partie en cours en revien au menu principale.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private void SaveClicked(object sender, EventArgs e)
    {
        Pm.SaveGame(FileSystem.AppDataDirectory);

        Page[] listPage = Navigation.NavigationStack.ToArray();
        for (int i = listPage.Length - 2; i > 1; i--)
        {
            Navigation.RemovePage(listPage[i]);
        }
        Navigation.RemovePage(listPage[listPage.Length - 1]);
    }

    /// <summary>
    /// Accioner quand l'utilisateur clique sur le bouton continuer du menu de victoire.
    /// Affiche le menu de fin de partie
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private async void ContinueClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new VictoryPage());
    }
}