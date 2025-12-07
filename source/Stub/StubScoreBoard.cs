using System;

namespace ModelPuissance4
{
    /// <summary>
    /// Classe dérivée de ScoreBoard utilisée comme stub pour les tests.
    /// Initialise automatiquement un tableau de scores avec des données fictives.
    /// </summary>
    public class StubScoreBoard : IScoreManager
    {
        /// <summary>
        /// Représente le tableau de scores pour les tests.
        /// </summary>
        public ScoreBoard ScoreBoard { get; private set; }

        /// <summary>
        /// Initialise une nouvelle instance de la classe StubScoreBoard avec un nombre maximum de scores.
        /// Remplit automatiquement la liste des scores avec des valeurs prédéfinies.
        /// </summary>
        /// <param name="nbScoreMax">Le nombre maximal de scores à conserver (par défaut à 5).</param>
        public StubScoreBoard(int nbScoreMax = 5) 
        {

            ScoreBoard = new ScoreBoard(nbScoreMax);
            LoadScoreBoard(string.Empty);
        }

        

        public void AddScore(int points, string? playerName)
        {
            ScoreBoard.AddScore(points, playerName);
        }

        public void LoadScoreBoard(string path)
        {
            AddScore(400, "Damien");
            AddScore(350, "Malo");
            AddScore(700, "Allan");
            AddScore(150, "Allan");
            AddScore(600, "Damien");
        }

        public void SaveScoreBoard(string path)
        {
            throw new NotImplementedException();
        }
    }
}
