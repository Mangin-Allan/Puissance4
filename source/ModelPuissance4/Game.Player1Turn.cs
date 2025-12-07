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
        /// Classe d'événement pour le tour du joueur 1.
        /// </summary>
        public class Player1TurnEventArgs : EventArgs
        {
            /// <summary>
            /// Obtient le joueur qui a joué son tour.
            /// </summary>
            public Player Player { get; private set; }
            public Piece Piece { get; private set; }
            /// <summary>
            /// Constructeur de la classe Player1TurnEventArgs.
            /// </summary>
            /// <param name="player">Le joueur ayant joué son tour.</param>
            /// <param name="piece">La pièce que va devoir jouer le joueur</param>
            public Player1TurnEventArgs(Player player, Piece piece) 
            {
                Player = player;
                Piece = piece;
            }

        }
        /// <summary>
        /// Se déclenche lorsque le joueur 1 joue son tour.
        /// </summary>
        public event EventHandler<Player1TurnEventArgs>? Player1Turn;
        /// <summary>
        /// Invoque l'événement Player1Turn avec les données fournies.
        /// </summary>
        /// <param name="args">Les données de l'événement représentant le tour du joueur 1.</param>
        protected virtual void OnPlayer1Turn(Player1TurnEventArgs args)
            => Player1Turn?.Invoke(this, args);
    }
}
