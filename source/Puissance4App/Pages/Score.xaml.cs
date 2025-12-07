using ModelPuissance4;


namespace Puissance4App.Pages;

public partial class Score : ContentPage
{
    /// <summary>
    /// Fait référance vers le puissance4manager global.
    /// </summary>
    public Puissance4Manager? Pm => (App.Current as App)?.Pm; 

	/// <summary>
	/// Permet de savoir si les dernier scores ou meilleur scores sont affichées.
	/// </summary>
	public enum ScoreType
	{
		HighScore,
		LastScore
	}

	private ScoreType scoreTypeProprety;
    /// <summary>
    /// Permet de savoir si les dernier scores ou meilleur scores sont affichées.
    /// </summary>
    public ScoreType ScoreTypeProprety
	{
		get => scoreTypeProprety;
		set
		{
            scoreTypeProprety = value;
			OnPropertyChanged();
		}
	}

    /// <summary>
    /// Créer la page des scores
    /// </summary>
    public Score()
	{
		Pm.ScoreManager.LoadScoreBoard(FileSystem.AppDataDirectory);
		InitializeComponent();
		BindingContext = Pm.ScoreManager.ScoreBoard.HighScore;
    }

    /// <summary>
    /// Si l'utilisateur clique se le bouton des meilleur scores.
    /// Affiche les meilleurs scores.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
    private void HishScoreClicked(object sender, EventArgs e)
    {

        BindingContext = Pm.ScoreManager.ScoreBoard.HighScore;
		ScoreTypeProprety = ScoreType.HighScore;
    }

    /// <summary>
    /// Si l'utilisateur clique se le bouton des dernier scores.
    /// Affiche les dernier scores.
    /// </summary>
    /// <param name="sender">Objet source</param>
    /// <param name="e">Argument de l'évenement</param>
	private void LastScoreClicked(object sender, EventArgs e)
	{
        ScoreTypeProprety = ScoreType.LastScore;
        BindingContext = Pm.ScoreManager.ScoreBoard.LastScore;
	}
}