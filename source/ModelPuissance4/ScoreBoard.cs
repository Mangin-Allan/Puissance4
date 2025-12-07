using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Runtime.Serialization;
using System.Collections;

namespace ModelPuissance4
{
    /// <summary>
    /// Classe représentant un tableau de scores pour le jeu Puissance 4.
    /// Elle conserve une liste des meilleurs scores ainsi que des derniers scores enregistrés.
    /// Implemente l'interface IScoreManager pour gérer les scores.
    /// </summary>
    [DataContract]
    public class ScoreBoard 
    {
        /// <summary>
        /// Obtient le nombre maximal de scores à conserver.
        /// </summary>
        [DataMember]
        public int NbScoreMax { get; private init; }

        /// <summary>
        /// List dans la quel sera sauvegardé les meilleurs scores.
        /// </summary>
        [DataMember(Name = "High Score")]
        private readonly List<Score> highScore = new List<Score>();

        /// <summary>
        /// Obtient la collection en lecture seule des meilleurs scores (classés par ordre décroissant de points).
        /// </summary>
        public ReadOnlyCollection<Score> HighScore { get; private set; }

        /// <summary>
        /// List dans laquelle sera sauvegarder les derniers scores.
        /// </summary>
        [DataMember(Name ="Last Score")]
        private readonly List<Score> lastScore = new List<Score>();

        /// <summary>
        /// Obtient la collection en lecture seule des derniers scores ajoutés (ordre chronologique inverse).
        /// </summary>
        public ReadOnlyCollection<Score> LastScore { get; private set; }


        /// <summary>
        /// Initialise une nouvelle instance de la classe ScoreBoard avec une limite de scores à conserver.
        /// </summary>
        /// <param name="nbScoreMax">Le nombre maximal de scores à conserver.</param>
        /// <exception cref="ArgumentOutOfRangeException">Lancé si nbScoreMax est inférieur ou égal à 0.</exception>
        public ScoreBoard(ScoreBoard scoreBoard)
        {
            NbScoreMax = scoreBoard.NbScoreMax;
            HighScore = scoreBoard.HighScore;
            LastScore = scoreBoard.LastScore;
        }

        /// <summary>
        /// Constructeur de ScoreBoard, Enregiste les dernies et meilleur scores avec une limite de score à sauvegarder.
        /// </summary>
        /// <param name="nbScoreMax">Nombre de score à sauvegarder au maximum.</param>
        /// <exception cref="ArgumentOutOfRangeException">Renvoie une exception si le nombre de score à sauvegarder est en dessou de 1.</exception>
        public ScoreBoard(int nbScoreMax)
        {
            if (nbScoreMax > 0)
                NbScoreMax = nbScoreMax;
            else
                throw new ArgumentOutOfRangeException($"Can't create a Score list with 0 or less elements");
            Init();
        }

        /// <summary>
        /// Permet de restaurer les scores à partir d'une sauvegarde.
        /// </summary>
        /// <param name="sc">Source de la sauvegarde.</param>
        [OnDeserialized]
        private void Init(StreamingContext sc = new StreamingContext())
        {


            HighScore = new ReadOnlyCollection<Score>(highScore);
            LastScore = new ReadOnlyCollection<Score>(lastScore);
        }



        /// <summary>
        /// Ajoute un score à la liste des scores. Met à jour les meilleurs scores et les derniers scores.
        /// </summary>
        /// <param name="newScore">Le score à ajouter.</param>
        public void AddScore(Score newScore)
        {
            int index;

            lastScore.Insert(0, newScore);
            if (lastScore.Count > NbScoreMax)
                lastScore.RemoveAt(NbScoreMax);

            if (highScore.Count == 0)
            {
                highScore.Add(newScore);
                return;
            }

            index = highScore.FindIndex(x => x.Points <= newScore.Points);
            if (index == -1)
                highScore.Add(newScore);
            else
                highScore.Insert(index, newScore);

            if (highScore.Count > NbScoreMax)
                highScore.RemoveAt(NbScoreMax);
        }

        /// <summary>
        /// Crée un nouveau score à partir d’un nombre de points et d’un nom de joueur, puis l’ajoute.
        /// </summary>
        /// <param name="points">Nombre de points du joueur.</param>
        /// <param name="playerName">Nom du joueur.</param>
        public void AddScore(int points, string? playerName)
        {
            AddScore(new Score(points, playerName));
        }

        /// <summary>
        /// Retourne une chaîne décrivant les meilleurs scores et les derniers scores.
        /// </summary>
        /// <returns>Une chaîne contenant les listes formatées des scores.</returns>
        public override string ToString()
        {
            StringBuilder toReturn = new StringBuilder();

            toReturn.Append("HighScore :\n");
            if (HighScore.Count == 0)
                toReturn.Append("No score\n");
            else
                foreach (Score score in highScore)
                {
                    toReturn.Append($"{score.ToString()}\n");
                }

            toReturn.Append("LastScore :\n");
            if (LastScore.Count == 0)
                toReturn.Append("No score");
            else
                foreach (Score score in lastScore)
                {
                    toReturn.Append($"{score.ToString()}\n");
                }

            return toReturn.ToString();
        }

        /// <summary>
        /// Permet de vider le tableau de score.
        /// </summary>
        public void ClearScoreBoard()
        {
            highScore.Clear();
            lastScore.Clear();

        }


    }
}
