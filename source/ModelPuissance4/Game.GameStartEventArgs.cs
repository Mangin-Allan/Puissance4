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
        /// Classe d'événement de début de partie.
        /// </summary>
        public class GameStartEventArgs : EventArgs
        {
            /// <summary>
            /// Constructeur de la classe GameStartEventArgs.
            /// </summary>
            public GameStartEventArgs() { }


        }
        /// <summary>
        /// Événement déclenché lorsque la partie commence.
        /// </summary>
        public event EventHandler<GameStartEventArgs>? GameStart;
        /// <summary>
        /// Invoque l'événement GameStart.
        /// </summary>
        /// <param name="args"> Arguments de l'événement.</param>
        protected virtual void OnGameStart(GameStartEventArgs args)
            => GameStart?.Invoke(this, args);
    }
    
}
