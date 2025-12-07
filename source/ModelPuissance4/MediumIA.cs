using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsolePuissance4;
using System.Security.Cryptography;

namespace ModelPuissance4
{
    /// <summary>
    /// Classe représentant une IA de difficulté moyenne.
    /// Hérite de la classe IA.
    /// </summary>
    public class MediumIA : IA
    {
        /// <summary>
        /// Récupère la dernière colonne jouée par l'IA.
        /// </summary>
        private Box LastMoove { get; set; } //modifier lorsqu'on fait jouer l'IA pas dans choose
        /// <summary>
        /// Constructeur de la classe MediumIA.
        /// <paramref name="color"> La couleur de la pièce de l'IA.</param>
        /// </summary>
        public MediumIA() : base()
        {
            LastMoove = new Box(RandomNumberGenerator.GetInt32(6), RandomNumberGenerator.GetInt32(7));
        }
        /// <summary>
        /// Fonction pour choisir une colonne où placer une pièce.
        /// </summary>
        /// <param name="board">Plateau de jeu actuel.</param>
        /// <param name="rules">Mode de jeu actuel.</param>
        /// <returns>La colonne choisie.</returns>
        public override int ChooseColumn(Board board, IRules rules)
        {
            for (int col = 0; col < board.board.GetLength(1); col++)
            {
                int row = board.board.GetLength(0) - 1;
                while (board.board[row, col].Full && row != 0)
                {
                    row--;
                }
                Box boxVerify = new Box(row, col);
                boxVerify.ChangeState(Piece.Player1Yellow);

                if (rules.VerifyColumn(board,boxVerify,Piece.Yellow) || rules.VerifyLine(board, boxVerify, Piece.Yellow))
                {
                    LastMoove = boxVerify;
                    return col;
                }
            }
                if (LastMoove.PositionY == 0)
            {
                return LastMoove.PositionY + RandomNumberGenerator.GetInt32(2);
            }
            return LastMoove.PositionY - 1 + RandomNumberGenerator.GetInt32(3);
        }
    }
}
