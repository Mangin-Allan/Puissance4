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
        /// Classe d'événement de choix de colonne invalide.
        /// </summary>
        public class InvalidChoiceEventArgs : EventArgs
        {

            /// <summary>
            /// Constructeur de la classe InvalidChoiceEventArgs.
            /// </summary>
            /// <param name="player"> Le joueur qui doit rechoisir sa colonne</param>
            public InvalidChoiceEventArgs() { }
        }
        /// <summary>
        /// Événement déclenché lorsqu'un joueur choisir une colonne invalide.
        /// </summary
        public event EventHandler<InvalidChoiceEventArgs>? InvalidChoice;

        /// <summary>
        /// Invoque l'événement InvalidChoiceEvent.
        /// </summary>
        /// <param name="args"> Arguments de l'événement.</param>
        protected virtual void OnInvalidChoice(InvalidChoiceEventArgs args)
               => InvalidChoice?.Invoke(this, args);

    }

}
