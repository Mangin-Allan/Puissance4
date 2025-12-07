using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.VisualBasic.FileIO;

namespace ModelPuissance4
{
    /// <summary>
    /// Permet de gérer et sauvegarder des scores.
    /// </summary>
    public class ScorePersistance : IScoreManager
    {
        /// <summary>
        /// Gestionnaire de scores qui est en charge de d'enregister et gérer les scores.
        /// </summary>
        public ScoreBoard ScoreBoard { get; private set; }

        /// <summary>
        /// Nom du ficher dans lequel persiste la partie.
        /// </summary>
        private const string scoreFileName = "Score.xml";

        /// <summary>
        /// Nombre de scores maximum à sauvegarder
        /// </summary>
        private int nbScoreSave = 5;

        /// <summary>
        /// Serialiseur qui est en charge de sérializer et désérialiser la sauvegarde.
        /// </summary>
        private DataContractSerializer scoreBoardSerializer { get; set; } =new DataContractSerializer(typeof(ScoreBoard), new Type[] { typeof(Score) });

        /// <summary>
        /// Constructeur qui charge au lancement les scores à partir d'un fichier.
        /// S'il n'a pas réussi, crée un nouveau score board rempie de scores vide.
        /// </summary>
        /// <param name="path">Chemin du dossier dans le quel est situé le ficher de sauvegarde.</param>
        public ScorePersistance(string path)
        {
            LoadScoreBoard(path);
            if(ScoreBoard is null)
            {
                ScoreBoard = new ScoreBoard(nbScoreSave);
                for(int i = 0; i < 5; i++)
                {
                    AddScore(0, " ");
                }
            }
        }

        /// <summary>
        /// Crée un nouveau score à partir d’un nombre de points et d’un nom de joueur, puis l’ajoute.
        /// </summary>
        /// <param name="points">Nombre de points du joueur.</param>
        /// <param name="playerName">Nom du joueur.</param>
        public void AddScore(int points, string? playerName)
        {
            ScoreBoard.AddScore((int)points, playerName);
        }

        /// <summary>
        /// Ajoute un score à la liste des scores. Met à jour les meilleurs scores et les derniers scores.
        /// </summary>
        /// <param name="newScore">Le score à ajouter.</param>
        public void AddScore(Score score)
        {
            ScoreBoard.AddScore(score);
        }

        /// <summary>
        /// Permet de charger la liste des scores à partir d'un ficher.
        /// </summary>
        /// <param name="path">Chemin vers le dossier dans lequel sauvegarder la liste des scores.</param>
        /// <returns>la partie sauvegardé.</returns>
        public void LoadScoreBoard(string path)
        {
            var filePath = Path.Combine(path, scoreFileName);
            Directory.SetCurrentDirectory(path);
            if (!File.Exists(scoreFileName))
            {
                return;
            }
            using (Stream stream = File.OpenRead(filePath))
            {
                ScoreBoard=new ScoreBoard(scoreBoardSerializer.ReadObject(stream) as ScoreBoard);  
            }
            
        }

        /// <summary>
        /// Permet d'enregister la liste des score dans un fichier.
        /// </summary>
        /// <param name="game">Partie à sauvegarder.</param>
        /// <param name="path">Chemin dossier dans lequel est contenu le ficher de sauvegarde.</param>
        public void SaveScoreBoard(string path)
        {
            var filePath = Path.Combine(path, scoreFileName);
            XmlWriterSettings settings = new XmlWriterSettings() { Indent = true };
            using (TextWriter tw = File.CreateText(filePath))
            {
                using (XmlWriter writer = XmlWriter.Create(tw, settings))
                {
                    scoreBoardSerializer.WriteObject(writer, ScoreBoard);
                }
            }

        }
    }
}
