using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ModelPuissance4
{
    /// <summary>
    /// Interface représentant les règles du jeu Puissance 4.
    /// </summary>
    public interface IRules
    {
        /// <summary>
        /// Fonction pour calculer le score de la partie.
        /// <paramref name="board"/> : Le plateau de jeu actuel.
        /// </summary>
        public int CalculateScore(Board board);
        /// <summary>
        /// Fonction pour déterminer la prochaine pièce à jouer.
        /// </summary>
        /// <returns>La pièce à jouer</returns>
        public Piece NextMove();
        /// <summary>
        /// Fonction pour vérifier si le coup joué fais gagner la partie.
        /// </summary>
        /// <param name="board">Le plateau de jeu</param>
        /// <param name="boxPlayed">L'emplacement de la dernière pièce jouée</param>
        /// <returns>true si le coup joué fais gagner la partie, sinon false</returns>
        public bool Verify(Board board, Box boxPlayed);

        public bool VerifyColumn(Board board, Box boxPlayed, Piece? color);

        public bool VerifyLine(Board board, Box boxPlayed, Piece? color);

        public bool VerifyDiagonalRight(Board board, Box boxPlayed, Piece? color);

        public bool VerifyDiagonalLeft(Board board, Box boxPlayed, Piece? color);

    }
}
