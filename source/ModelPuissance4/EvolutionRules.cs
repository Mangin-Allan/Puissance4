using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ModelPuissance4
{
    /// <summary>
    /// Représente les règles du mode Evolution pour le jeu Puissance 4.
    /// Dans ce mode, chaque joueur joue avec une couleur aléatoire (rouge ou jaune) à chaque tour.
    /// Le premier joueur à aligner 4 pièces de la même couleur (quelle que soit leur origine) gagne.
    /// </summary>
    [DataContract]
    public class EvolutionRules : IRules
    {
        /// <summary>
        /// Nombre de coups joués depuis le début de la partie.
        /// </summary>
        [DataMember]
        private int NumberMoove { get; set; }

        /// <summary>
        /// Indique si la partie a commencé.
        /// </summary>
        private bool HasStarted { get; set; } = false;

        /// <summary>
        /// Indique le joueur courant.
        /// </summary>
        [DataMember]
        private Piece CurrentPlayer { get; set; }

        /// <summary>
        /// Générateur aléatoire utilisé pour assigner une couleur aléatoire à chaque coup.
        /// </summary>
        private static RandomNumberGenerator Rdm = RandomNumberGenerator.Create();

        /// <summary>
        /// Initialise une nouvelle instance des règles Evolution avec le premier joueur spécifié.
        /// </summary>
        /// <param name="firstPlayer">Le joueur qui commence la partie.</param>
        public EvolutionRules(Piece firstPlayer)
        {
            this.CurrentPlayer = firstPlayer;
        }

        /// <summary>
        /// Détermine la prochaine pièce à jouer, avec une couleur aléatoire.
        /// </summary>
        /// <returns>La pièce à jouer, incluant le joueur et la couleur.</returns>
        public Piece NextMove()
        {
            Piece color;
            byte[] random = new byte[4];
            Rdm.GetBytes(random);
            color = (random[0] % 2 == 1) ? Piece.Red : Piece.Yellow;

            if (!HasStarted)
            {
                HasStarted = true;
                return Piece.Player1 | color;
            }

            NumberMoove++;
            if (CurrentPlayer == Piece.Player1)
            {
                CurrentPlayer = Piece.Player2;
                return Piece.Player2 | color;
            }
            CurrentPlayer = Piece.Player1;
            return Piece.Player1 | color;
        }

        /// <summary>
        /// Calcule un score en fonction du nombre de coups joués.
        /// </summary>
        /// <param name="board">Le plateau de jeu.</param>
        /// <returns>Le score calculé.</returns>
        public int CalculateScore(Board board)
        {
            return (int)(Math.Exp(Math.Log(board.board.GetLength(1) * board.board.GetLength(0)) - Math.Log(NumberMoove)) * 100);
        }

        /// <summary>
        /// Vérifie si le coup joué déclenche une victoire (alignement de 4 pièces de même couleur).
        /// </summary>
        /// <param name="board">Le plateau de jeu.</param>
        /// <param name="boxPlayed">La case jouée.</param>
        /// <returns>Vrai si une victoire est détectée, sinon faux.</returns>
        public bool Verify(Board board, Box boxPlayed)
        {
            if (boxPlayed.CurrentPiece == null) return false;

            Piece color = (boxPlayed.CurrentPiece & Piece.Red) == Piece.Red ? Piece.Red : Piece.Yellow;

            return VerifyColumn(board, boxPlayed, color)
                || VerifyLine(board, boxPlayed, color)
                || VerifyDiagonalRight(board, boxPlayed, color)
                || VerifyDiagonalLeft(board, boxPlayed, color);
        }

        /// <summary>
        /// Vérifie un alignement vertical de 4 pièces de même couleur.
        /// </summary>
        /// <param name="board">Le plateau de jeu</param>
        /// <param name="boxPlayed">La dernière case jouée</param>
        /// <param name="color">La couleur de la pièce jouée</param>
        /// <returns>True si le coup joué fais gagner la partie, sinon false</returns>
        public bool VerifyColumn(Board board, Box boxPlayed, Piece? color)
        {
            int pieceCheck = 0;
            for (int i = 1; boxPlayed.PositionX + i < board.numberRow &&
                (board[boxPlayed.PositionX + i, boxPlayed.PositionY].CurrentPiece & color) == (boxPlayed.CurrentPiece & color); i++)
            {
                pieceCheck++;
                if (pieceCheck == 3) return true;
            }
            return false;
        }

        /// <summary>
        /// Vérifie un alignement horizontal de 4 pièces de même couleur.
        /// </summary>
        /// <param name="board">Le plateau de jeu</param>
        /// <param name="boxPlayed">La dernière case jouée</param>
        /// <param name="color">La couleur de la pièce jouée</param>
        /// <returns>True si le coup joué fais gagner la partie, sinon false</returns>
        public bool VerifyLine(Board board, Box boxPlayed, Piece? color)
        {
            int pieceCheck = 0;
            int row = boxPlayed.PositionX;
            int column = boxPlayed.PositionY;

            for (int i = 1; column + i < board.numberColumns &&
                (board[row, column + i].CurrentPiece & color) == (boxPlayed.CurrentPiece & color); i++)
            {
                pieceCheck++;
            }
            for (int i = 1; column - i >= 0 &&
                (board[row, column - i].CurrentPiece & color) == (boxPlayed.CurrentPiece & color); i++)
            {
                pieceCheck++;
            }

            return pieceCheck >= 3;
        }

        /// <summary>
        /// Vérifie un alignement diagonal de bas-gauche à haut-droit de 4 pièces de même couleur.
        /// </summary>
        /// <param name="board">Le plateau de jeu</param>
        /// <param name="boxPlayed">La dernière case jouée</param>
        /// <param name="color">La couleur de la pièce jouée</param>
        /// <returns>True si le coup joué fais gagner la partie, sinon false</returns>
        public bool VerifyDiagonalRight(Board board, Box boxPlayed, Piece? color)
        {
            int pieceCheck = 0;
            int row = boxPlayed.PositionX;
            int column = boxPlayed.PositionY;

            for (int i = 1; i <= 4; i++)
            {
                if (row + i < board.numberRow && column - i >= 0 &&
                    (board[row + i, column - i].CurrentPiece & color) == (boxPlayed.CurrentPiece & color))
                {
                    pieceCheck++;
                }
                if (row - i >= 0 && column + i < board.numberColumns &&
                    (board[row - i, column + i].CurrentPiece & color) == (boxPlayed.CurrentPiece & color))
                {
                    pieceCheck++;
                }
            }

            return pieceCheck >= 3;
        }

        /// <summary>
        /// Vérifie un alignement diagonal de haut-gauche à bas-droit de 4 pièces de même couleur.
        /// </summary>
        /// <param name="board">Le plateau de jeu</param>
        /// <param name="boxPlayed">La dernière case jouée</param>
        /// <param name="color">La couleur de la pièce jouée</param>
        /// <returns>True si le coup joué fais gagner la partie, sinon false</returns>
        public bool VerifyDiagonalLeft(Board board, Box boxPlayed, Piece? color)
        {
            int pieceCheck = 0;
            int row = boxPlayed.PositionX;
            int column = boxPlayed.PositionY;

            for (int i = 1; i <= 4; i++)
            {
                if (row + i < board.numberRow && column + i < board.numberColumns &&
                    (board[row + i, column + i].CurrentPiece & color) == (boxPlayed.CurrentPiece & color))
                {
                    pieceCheck++;
                }
                if (row - i >= 0 && column - i >= 0 &&
                    (board[row - i, column - i].CurrentPiece & color) == (boxPlayed.CurrentPiece & color))
                {
                    pieceCheck++;
                }
            }

            return pieceCheck >= 3;
        }
    }
}
