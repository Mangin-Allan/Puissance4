using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ConsolePuissance4;
using static ModelPuissance4.Human;

namespace ModelPuissance4
{

    /// <summary>
    /// Représente le jeu Puissance 4.
    /// </summary>
    [DataContract, KnownType(typeof(Player)), KnownType(typeof(EvolutionRules)), KnownType(typeof(Board)), KnownType(typeof(RegularRules))]
    public partial class Game
    {
        /// <summary>
        /// Score de la partie.
        /// </summary>
        [DataMember]
        public int Score { get; private set; } = 0;

        /// <summary>
        /// Joueur n°1 sur le quel va être fait les appels pour le choix du prochain mouvement.
        /// </summary>
        [DataMember]
        public Player Player1 { get; private init; }

        /// <summary>
        /// Joueur n°2 sur le quel va être fait les appels pour le choix du prochain mouvement.
        /// </summary>
        [DataMember]
        public Player Player2 { get; private init; }

        /// <summary>
        /// Règles à suivre pour le jeu.
        /// </summary>
        [DataMember]
        public IRules Rule { get; private init; }

        /// <summary>
        /// Le plateau de jeu sur le quel jouer.
        /// </summary>
        [DataMember]
        public Board Board { get; private set; }

        /// <summary>
        /// True si la partie est en cours, sinon false.
        /// </summary>
        public bool InGame { get; private set; }

        /// <summary>
        /// True si la partie est terliné, sinon false.
        /// </summary>
        public bool IsFinished { get; private set; } = false;
        
        /// <summary>
        /// Le joueur au quel c'est le tour de jouer
        /// </summary>
        [DataMember]
        private Player currentPlayer;

        /// <summary>
        /// Permet de mettre en pause le jeu, ou de le reprendre.
        /// True pour la pause, et false pour la reprise du jeu.
        /// </summary>
        public bool IsPause { get; set; } = false;




        /// <summary>
        /// Constructeur de la classe Game.
        /// </summary>
        /// <param name="player1"> Le premier joueur.</param>
        /// <param name="player2">Le deuxième joueur.</param>
        /// <param name="rule"> Le mode de jeu.</param>
        public Game(Player player1, Player player2, IRules rule)
        {

            Board = new Board();

            Player1 = player1;
            Player2 = player2;
            Rule = rule;

            currentPlayer = Player1;
        }
        /// <summary>
        /// Constructeur qui permet de reprendre un jeu en cours, effectue une copie de tout les paramètres du jeu passé en paramètre
        /// </summary>
        /// <param name="game">Jeu sur lequel copier les paramètres</param>
        public Game(Game game)
        {
            Player1 = game.Player1;
            Player2 = game.Player2;
            Rule = game.Rule;
            currentPlayer = game.currentPlayer;
            Board.FlatBoard = game.Board.FlatBoard;
        }

        /// <summary>
        /// Permet de restaurer la partie à partir d'une sauvegarde.
        /// </summary>
        /// <param name="sc">Source de la sauvegarde.</param>
        [OnDeserialized]
        private void Init(StreamingContext sc = new StreamingContext())
        {
            if (currentPlayer.Equals(Player1)) currentPlayer = Player1;
            else currentPlayer = Player2;
        }
        /// <summary>
        /// Démarre la partie.
        /// </summary>
        public async Task StartGame()
        {
            Piece pieceToAdd;
            int columnPlayed, linePlayed;
            InGame = true;
            OnGameStart(new GameStartEventArgs());
            while (InGame)
            {
                await Task.Delay(1000);
                while (IsPause)
                {
                    
                    await Task.Delay(100);
                }
                pieceToAdd = Rule.NextMove();
                do{
                    if (currentPlayer.Equals(Player1)) OnPlayer1Turn(new Player1TurnEventArgs(currentPlayer, pieceToAdd));
                    else OnPlayer2Turn(new Player2TurnEventArgs(currentPlayer, pieceToAdd));
                    if (currentPlayer is Human currentHuman)
                    {
                        OnPlayerColumnChoice(new PlayerColumnChoiceEventArgs(currentHuman));

                    }
                    try
                    {
                        columnPlayed = await Task.Run(() => currentPlayer.ChooseColumn(Board, Rule));
                    }
                    catch (IndexOutOfRangeException exception)
                    {
                        OnInvalidChoice(new InvalidChoiceEventArgs());
                        columnPlayed = await Task.Run(() => currentPlayer.ChooseColumn(Board, Rule));
                    }
                    linePlayed = Board.AddPiece(columnPlayed, pieceToAdd);
                    if(linePlayed == -1) OnInvalidMove(new InvalidMoveEventArgs(columnPlayed,currentPlayer,Board));
                }while(linePlayed == -1);
                OnBoardChange(new BoardChangedEventArgs(Board));
                if (Rule.Verify(Board, Board[linePlayed,columnPlayed ]))
                {
                    OnGameOver(new GameOverEventArgs(currentPlayer,Rule.CalculateScore(Board)));
                    InGame = false;
                    IsFinished = true;
                }

                currentPlayer = (currentPlayer == Player1) ? Player2 : Player1;
                if (Board.IsFull())
                {
                    OnGameOver(new GameOverEventArgs(null,0));
                    InGame = false;
                    IsFinished= true;
                }
                
            }
            

        }

    }
}
