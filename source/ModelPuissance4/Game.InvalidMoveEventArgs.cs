using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelPuissance4
{
    /// <summary>
    /// Représente le jeu Puissance 4.
    /// </summary>
    public partial class Game
    {
        /// <summary>
        /// Classe d'événement pour les mouvements invalides.
        /// </summary>
        public class InvalidMoveEventArgs : EventArgs
        {
            /// <summary>
            /// Obtient l'index de la colonne dans laquelle le mouvement invalide a été tenté.
            /// </summary>
            public int Column { get; private set; }

            /// <summary>
            /// Obtient le joueur qui a tenté le mouvement invalide.
            /// </summary>
            public Player Player { get; private set; }

            /// <summary>
            /// Obtient l'état actuel du plateau de jeu au moment du mouvement invalide.
            /// </summary>
            public Board Board { get; private set; }

            /// <summary>
            /// Constructeur de la classe InvalidMoveEventArgs.
            /// </summary>
            /// <param name="column">La colonne ciblée par le mouvement invalide.</param>
            /// <param name="player">Le joueur ayant tenté le mouvement invalide.</param>
            /// <param name="board">L'état du plateau au moment du mouvement.</param>
            public InvalidMoveEventArgs(int column, Player player, Board board)
            {
                Column = column;
                Player = player;
                Board = board;
            }
        }

        /// <summary>
        /// Se déclenche lorsqu'un mouvement invalide est effectué.
        /// </summary>
        public event EventHandler<InvalidMoveEventArgs>? InvalidMove;

        /// <summary>
        /// Déclenche l'événement InvalidMove avec les données fournies.
        /// </summary>
        /// <param name="args">Les données de l'événement représentant le mouvement invalide.</param>
        protected virtual void OnInvalidMove(InvalidMoveEventArgs args)
            => InvalidMove?.Invoke(this, args);
    }
}
