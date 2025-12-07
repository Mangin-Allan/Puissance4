using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelPuissance4
{
    /// <summary>
    /// Interface pour gérer la reprise d'une partie sauvegardée.
    /// </summary>
    public interface IGameManager
    {
        /// <summary>
        /// Récupère la partie sauvegardée.
        /// </summary>
        /// <param name="path">Chemin vers de dossier du ficher de sauvegarde de la partie</param>
        public Game LoadGame(string path);

        /// <summary>
        /// Sauvegarde une parti dans un ficher donné
        /// </summary>
        /// <param name="game">Parti à sauvegarder</param>
        /// <param name="path">Chemin vers de dossier du ficher de sauvegarde de la partie/param>
        public void SaveGame(Game game, string path);
    }
}