using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelPuissance4
{
    /// <summary>
    /// Classe principale pour gérer le jeu Puissance 4.
    /// </summary>
    public partial class Puissance4Manager
    {
        /// <summary>
        /// Récupère le jeu en cours.
        /// </summary>
        private Game? CurrentGame { get; set; } = null;

        /// <summary>
        /// Récupère le gestionnaire de score.
        /// </summary>
        public IScoreManager ScoreManager { get; private set; }

        /// <summary>
        /// Permet d'accéder au plateur de la partie en cours
        /// </summary>
        public Board? Board => CurrentGame?.Board;

        /// <summary>
        /// Permet d'accéder au 1er joueur de la partie en cours
        /// </summary>
        public Player? Player1 => CurrentGame?.Player1;

        /// <summary>
        /// Permet d'accéder au 2e joueur de la partie en cours
        /// </summary>
        public Player? Player2 => CurrentGame?.Player2;

        /// <summary>
        /// Permet d'accéder aux règle de la partie cours
        /// </summary>
        public IRules? Rules => CurrentGame?.Rule;

        /// <summary>
        /// Permet de savoir si la parti en cours est finit
        /// </summary>
        public bool? IsFinished => CurrentGame?.IsFinished;


        public IGameManager GameManager { get; private set; }
        /// <summary>
        /// Constructeur de la classe Puissance4Manager.
        /// </summary>
        /// <param name="scoreManager">Interface de gestion des scores.</param>
        public Puissance4Manager(IScoreManager scoreManager, IGameManager gameManager)
        {
            ScoreManager = scoreManager;
            GameManager = gameManager;
           
        }
        
        /// <summary>
        /// Crée une nouvelle partie avec les joueurs et les règles spécifiés.
        /// </summary>
        /// <param name="player1">Joueur 1.</param>
        /// <param name="player2">Joueur 2.</param>
        /// <param name="rules">Mode de jeu.</param>
        public void NewGame(Player player1, Player player2, IRules rules)
        {
            CurrentGame = new Game(player1, player2, rules);
            
            eventSet();
        }

        /// <summary>
        /// Permet de charger une partie en cours dans un ficher à l'aide du gestionaire passé à la construction
        /// </summary>
        /// <param name="path">Chemin vers de dossier du ficher de sauvegarde de la partie</param>
        public void LoadGame(string path)
        {
            if (GameManager != null)
            {
                CurrentGame = GameManager.LoadGame(path);
                eventSet();
            }
        }
        /// <summary>
        /// Établit l'événement de début de partie.
        /// </summary>
        public async void StartGame()
        {
            if(CurrentGame == null)
                throw new ArgumentNullException("Impossible de lancer une game null");
            await CurrentGame.StartGame(); 
        }

        /// <summary>
        /// switch qui permet de mettre en pause ou reprendre la partie
        /// </summary>
        public void PauseRemuseGame()
        {
            if (CurrentGame != null)
                CurrentGame.IsPause = !CurrentGame.IsPause;
            
        }

        /// <summary>
        /// Sauvegare la partie en cours dans un ficher à l'aide du gestionaire passé à la construction
        /// </summary>
        /// <param name="path">Chemin vers de dossier du ficher de sauvegarde de la partie</param>
        public void SaveGame(string path)
        {
            if(CurrentGame!= null && CurrentGame.IsPause)
            {
                GameManager.SaveGame(CurrentGame,path);
            }
        }

    }
}
