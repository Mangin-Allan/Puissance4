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
        /// Classe d'événement de choix de colonne.
        /// </summary>
        public class PlayerColumnChoiceEventArgs : EventArgs
        {
            public Human Human { get; private set; }

            /// <summary>
            /// Constructeur de la classe PlayerColumnChoiceEventArgs.
            /// </summary>
            /// <param name="player"> Le joueur qui va choisir la colonne de jeu</param>
            public PlayerColumnChoiceEventArgs(Human player) 
            {
                Human = player;
            }
        }
        /// <summary>
        /// Événement déclenché juste avant d'appeler la méthode ChooseColumn.
        /// </summary
        public event EventHandler<PlayerColumnChoiceEventArgs>? PlayerColumnChoice;

        /// <summary>
        /// Invoque l'événement PlayerColumnChoice.
        /// </summary>
        /// <param name="args"> Arguments de l'événement.</param>
        protected virtual void OnPlayerColumnChoice(PlayerColumnChoiceEventArgs args)
               => PlayerColumnChoice?.Invoke(this, args);

    }

}
