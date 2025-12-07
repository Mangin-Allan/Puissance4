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
        /// Classe d'événement pour le tour du joueur 2.
        /// </summary>
        public class Player2TurnEventArgs : EventArgs
        {
            /// <summary>
            /// Obtient le joueur qui a joué son tour.
            /// </summary>
            public Player Player { get; private set; }
            public Piece Piece { get; private set; }
            /// <summary>
            /// Constructeur de la classe Player2TurnEventArgs.
            /// </summary>
            /// <param name="player">Le joueur ayant joué son tour.</param>
            /// <param name="piece">La pièce que va devoir jouer le joueur</param>
            public Player2TurnEventArgs(Player player, Piece piece)
            {
                Player = player;
                Piece = piece;
            }

        }
        /// <summary>
        /// Se déclenche lorsque le joueur 2 joue son tour.
        /// </summary>
        public event EventHandler<Player2TurnEventArgs>? Player2Turn;
        /// <summary>
        /// Invoque l'événement Player2Turn avec les données fournies.
        /// </summary>
        /// <param name="args">Les données de l'événement représentant le tour du joueur 2.</param>
        protected virtual void OnPlayer2Turn(Player2TurnEventArgs args)
            => Player2Turn?.Invoke(this, args);
    }
}
