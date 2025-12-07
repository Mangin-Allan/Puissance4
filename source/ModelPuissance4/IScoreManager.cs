using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelPuissance4
{
    /// <summary>
    /// Interface pour gérer les scores des joueurs.
    /// </summary>
    public interface IScoreManager
    {
        public ScoreBoard ScoreBoard { get; }

        /// <summary>
        /// Récupère le tableau de scores.
        /// </summary>
        /// <summary>
        /// Ajoute un score au management des scores.
        /// </summary>
        /// <param name="points">le nombre de points à ajouter.</param>
        /// <param name="playerName">Le gagnant de la partie.</param>
        public void AddScore(int points, string? playerName);

        /// <summary>
        /// Récupère la liste des score sauvgardées
        /// </summary>
        /// <param name="path">Chemin vers le dossier dans lequel sauvegarder la liste des scores.</param>
        public void LoadScoreBoard(string path);

        /// <summary>
        /// Sauvegarde les scores dans un ficher
        /// </summary>
        /// <param name="path">Chemain vers le dossier dans lequel sauvegarder la liste des scores.</param>
        public void SaveScoreBoard(string path);
    }
}
