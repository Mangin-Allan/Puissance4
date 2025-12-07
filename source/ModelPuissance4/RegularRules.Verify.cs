using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelPuissance4
{
    /// <summary>
    /// Classe représentant les règles du jeu Puissance 4 traditionnelles.
    /// Implemente l'interface IRules.
    /// </summary>
    public partial class RegularRules : IRules
    {
        /// <summary>
        /// Vérifie un alignement vertical de 4 pièces de même couleur.
        /// </summary>
        /// <param name="board">Plateau de jeu actuel.</param>
        /// <param name="boxPlayed">Dernière case jouée.</param>
        /// <returns>True si le coup joué fais gagner la partie, sinon false</returns>
        public bool VerifyColumn(Board board, Box boxPlayed, Piece? color)
        {
            int pieceCheck = 0;

            if (boxPlayed.PositionX + 1 >= board.numberRow  ) return false;
            for (int i = 1; boxPlayed.PositionX + i < board.numberRow   && board[boxPlayed.PositionX + i, boxPlayed.PositionY].CurrentPiece == boxPlayed.CurrentPiece; i++)
            {
                pieceCheck++;

                if (pieceCheck == 3)
                {
                    return true;
                }
            }

            return false;
        }
        /// <summary>
        /// Vérifie un alignement horizontal de 4 pièces de même couleur.
        /// </summary>
        /// <param name="board">Plateau de jeu actuel.</param>
        /// <param name="boxPlayed">Dernière case jouée.</param>
        /// <returns>True si le coup joué fais gagner la partie, sinon false</returns>
        public bool VerifyLine(Board board, Box boxPlayed, Piece? color)
        {
            int pieceCheck = 0;
            int row = boxPlayed.PositionX;
            int column = boxPlayed.PositionY;
            for (int i = 1; column + i < board.numberColumns  && board[row, column + i].CurrentPiece == boxPlayed.CurrentPiece; i++)
            {

                pieceCheck++;
            }
            for (int i = 1; column - i >= 0 && board[row, column - i].CurrentPiece == boxPlayed.CurrentPiece; i++)
            {
                pieceCheck++;
            }
            return pieceCheck >= 3 ? true : false;
        }
        /// <summary>
        /// Vérifie un alignement diagonal de 4 pièces de même couleur (diagonale droite).
        /// </summary>
        /// <param name="board">Plateau de jeu actuel.</param>
        /// <param name="boxPlayed">Dernière case jouée.</param>
        /// <returns>True si le coup joué fais gagner la partie, sinon false</returns>
        public bool VerifyDiagonalRight(Board board, Box boxPlayed, Piece? color)
        {
            int pieceCheck = 0;
            int row = boxPlayed.PositionX;
            int column = boxPlayed.PositionY;
            for (int i = 1; i <= 4; i++)
            {
                if ( row + i < board.numberRow   && column - i >= 0 && board[row + i, column - i].CurrentPiece == boxPlayed.CurrentPiece)
                {

                    pieceCheck++;
                }
                if (row - i >= 0 && column + i < board.numberColumns  && board[row - i, column + i].CurrentPiece == boxPlayed.CurrentPiece) 
                {

                    pieceCheck++;
                }
            }
            return pieceCheck >= 3 ? true : false;
        }
        /// <summary>
        /// Vérifie un alignement diagonal de 4 pièces de même couleur (diagonale gauche).
        /// </summary>
        /// <param name="board">Plateau de jeu actuel.</param>
        /// <param name="boxPlayed">Dernière case jouée.</param>
        /// <returns>True si le coup joué fais gagner la partie, sinon false</returns>
        public bool VerifyDiagonalLeft(Board board, Box boxPlayed, Piece? color)
        {

            int pieceCheck = 0;
            int row = boxPlayed.PositionX;
            int column = boxPlayed.PositionY;
            for (int i = 1; i <= 4; i++)
            {
                if (row + i < board.numberRow   && column + i < board.numberColumns  && board[row + i, column + i].CurrentPiece == boxPlayed.CurrentPiece)
                {
                    pieceCheck++;
                }
                if (row - i >= 0 && column - i >= 0 && board[row - i, column - i].CurrentPiece == boxPlayed.CurrentPiece)
                {
                    pieceCheck++;
                }
            }
            return pieceCheck >= 3 ? true : false;
        }
        /// <summary>
        /// Vérifie si le coup joué fais gagner la partie.
        /// </summary>
        /// <param name="board">Plateau de jeu actuel.</param>
        /// <param name="boxPlayed">Dernière case jouée.</param>
        /// <returns>True si le coup joué fais gagner la partie, sinon false</returns>
        public bool Verify(Board board, Box boxPlayed)
        {
            if(boxPlayed.CurrentPiece == null) return false;
            return VerifyColumn(board, boxPlayed,null) || VerifyLine(board, boxPlayed,null) || VerifyDiagonalRight(board, boxPlayed,null) || VerifyDiagonalLeft(board, boxPlayed,null);
        }
    }
}
