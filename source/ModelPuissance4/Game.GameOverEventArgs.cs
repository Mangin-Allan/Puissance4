using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelPuissance4
{
    /// <summary>
    /// Réprésente le jeu Puissance 4.
    /// </summary>
    public partial class Game
    {
        /// <summary>
        /// Classe d'événement de fin de partie.
        /// </summary>
        public class GameOverEventArgs : EventArgs
        {
            public Player? Winner { get; private set; }
            public int Score { get; private set; }
            /// <summary>
            /// Constructeur de la classe GameOverEventArgs.
            /// </summary>
            /// <param name="score"> Le score de la partie.</param>
            /// <param name="winner"> Le joueur gagnant.</param>
            public GameOverEventArgs(Player? winner, int score)
            {
                Winner = winner;
                Score = score;
            }
        }
        /// <summary>
        /// Événement déclenché lorsque la partie est terminée.
        /// </summary>
        /// 
        public event EventHandler<GameOverEventArgs>? GameOver;
        /// <summary>
        /// Invoque l'événement GameOver.
        /// </summary>
        /// <param name="args">Arguments de l'événement.</param>
        protected virtual void OnGameOver(GameOverEventArgs args)
            => GameOver?.Invoke(this, args);
    }


}
