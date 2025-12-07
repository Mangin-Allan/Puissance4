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
        /// Classe d'événement de changement de plateau.
        /// </summary>
        public class BoardChangedEventArgs : EventArgs
        {
            public Board Board { get; private init; }
            /// <summary>
            /// Constructeur de la classe BoardChangedEventArgs.
            /// </summary>
            /// <param name="board"> Le plateau de jeu modifié.</param>
            public BoardChangedEventArgs(Board board) => this.Board = board;
        }

        /// <summary>
        /// Événement déclenché lorsque le plateau de jeu change.
        /// </summary>
        public event EventHandler<BoardChangedEventArgs> BoardChanged;

        /// <summary>
        /// Invoque l'événement BoardChanged.
        /// </summary>
        protected virtual void OnBoardChange(BoardChangedEventArgs args)
            => BoardChanged?.Invoke(this, args);
    }
}
