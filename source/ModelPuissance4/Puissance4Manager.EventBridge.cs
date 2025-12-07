using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ModelPuissance4.Game;
using static ModelPuissance4.Human;

namespace ModelPuissance4
{
    /// <summary>
    /// Classe principale pour gérer le jeu Puissance 4.
    /// </summary>
    public partial class Puissance4Manager
    {
        /// <summary>
        /// Événement déclenché lorsque la partie est terminée.
        /// </summary>
        public event EventHandler<GameOverEventArgs>? GameOver;

        /// <summary>
        /// Invoque l'événement GameOver.
        /// Sauvegarede le score de la partie.
        /// </summary>
        /// <param name="src">Objet source.</param>
        /// <param name="args">Arguments de l'événement</param>
        protected virtual void OnGameOver(object? src, GameOverEventArgs args)
        {
            if (args.Winner != null)
            {
                ScoreManager.AddScore(args.Score, args.Winner.Pseudo);
            }
            GameOver?.Invoke(src, args);
            
        }

        /// <summary>
        /// Événement déclenché lorsque le plateau de jeu change.
        /// </summary>
        public event EventHandler<BoardChangedEventArgs>? BoardChanged;

        /// <summary>
        /// Invoque l'événement BoardChanged.
        /// </summary>
        /// <param name="src">objet source</param>
        /// <param name="args">Arguments de l'événement</param>
        protected virtual void OnBoardChange(object? src, BoardChangedEventArgs args) => BoardChanged?.Invoke(src, args);

        /// <summary>
        /// Événement déclenché lorsque la partie commence.
        /// </summary>
        public event EventHandler<GameStartEventArgs>? GameStart;

        /// <summary>
        /// Invoque l'événement GameStart.
        /// </summary>
        /// <param name="src">Objet source.</param>
        /// <param name="args">Arguments de l'événement.</param>
        protected virtual void OnGameStart(object? src, GameStartEventArgs args) => GameStart?.Invoke(src, args);

        /// <summary>
        /// Se déclenche lorsqu'un mouvement invalide est effectué.
        /// </summary>
        public event EventHandler<InvalidMoveEventArgs>? InvalidMove;

        /// <summary>
        /// Déclenche l'événement InvalidMove avec les données fournies.
        /// </summary>
        /// <param name="src">Objet source.</param>
        /// <param name="args">Les données de l'événement représentant le mouvement invalide.</param>
        protected virtual void OnInvalidMove(object? src, InvalidMoveEventArgs args) => InvalidMove?.Invoke(src, args);

        /// <summary>
        /// Se déclenche lorsque le joueur 1 joue son tour.
        /// </summary>
        public event EventHandler<Player1TurnEventArgs>? Player1Turn;

        /// <summary>
        /// Invoque l'événement Player1Turn avec les données fournies.
        /// </summary>
        /// <param name="src">Objet source.</param>
        /// <param name="args">Les données de l'événement représentant le tour du joueur 1.</param>
        protected virtual void OnPlayer1Turn(object? src, Player1TurnEventArgs args) => Player1Turn?.Invoke(src, args);

        /// <summary>
        /// Se déclenche lorsque le joueur 1 joue son tour.
        /// </summary>
        public event EventHandler<Player2TurnEventArgs>? Player2Turn;

        /// <summary>
        /// Invoque l'événement Player2Turn avec les données fournies.
        /// </summary>
        /// <param name="src">Objet source.</param>
        /// <param name="args">Les données de l'événement représentant le tour du joueur .</param>
        protected virtual void OnPlayer2Turn(object? src, Player2TurnEventArgs args) => Player2Turn?.Invoke(src, args);

        /// <summary>
        /// Événement déclenché juste avant d'appeler la méthode ChooseColumn.
        /// </summary>
        public event EventHandler<PlayerColumnChoiceEventArgs>? PlayerColumnChoice;

        /// <summary>
        /// Invoque l'événement PlayerColumnChoice.
        /// </summary>
        /// <param name="src">Objet source.</param>
        /// <param name="args">Arguments de l'événement.</param>
        protected virtual void OnPlayerColumnChoice(object? src, PlayerColumnChoiceEventArgs args) => PlayerColumnChoice?.Invoke(src, args);

        /// <summary>
        /// Événement déclenché lorsqu'un joueur choisir une colonne invalide.
        /// </summary>
        public event EventHandler<InvalidChoiceEventArgs>? InvalidChoice;

        /// <summary>
        /// Invoque l'événement InvalidChoiceEvent.
        /// </summary>
        /// <param name="src">Objet source.</param>
        /// <param name="args">Arguments de l'événement.</param>
        protected virtual void OnInvalidChoice(object? src,InvalidChoiceEventArgs args) => InvalidChoice?.Invoke(this, args);

        /// <summary>
        /// Permet de racorder tout les évènement de game à ceux de puissance4manager, qui eux relie l'utilisateur.
        /// </summary>
        private void eventSet()
        {
            if (CurrentGame != null)
            {
                CurrentGame.GameOver += OnGameOver;
                CurrentGame.BoardChanged += OnBoardChange;
                CurrentGame.GameStart += OnGameStart;
                CurrentGame.InvalidMove += OnInvalidMove;
                CurrentGame.Player1Turn += OnPlayer1Turn;
                CurrentGame.Player2Turn += OnPlayer2Turn;
                CurrentGame.PlayerColumnChoice += OnPlayerColumnChoice;
                CurrentGame.InvalidChoice += OnInvalidChoice;

            }
        }
    }
}
