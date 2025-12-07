// See https:aka.ms/new-console-template for more information
using System;
using System.ComponentModel.Design;
using System.IO.Pipelines;
using System.Runtime.CompilerServices;
using System.Text;
using ConsolePuissance4;
using ModelPuissance4;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Xml;
using static ModelPuissance4.Game;

namespace ConsolePuissance4
{
    class Program
    {
        static int OnChoosing()
        {
            string? column = Console.ReadLine();
            switch (column)
            {
                case "1":
                    return 0;
                case "2":
                    return 1;
                case "3":
                    return 2;
                case "4":
                    return 3;
                case "5":
                    return 4;
                case "6":
                    return 5;
                case "7":
                    return 6;
                default:
                    throw new IndexOutOfRangeException("Index hors limites du plateau.");

            }
        }

        static void PrintBoard(object? source, Game.BoardChangedEventArgs args)
        {
            StringBuilder printBoard = new StringBuilder();
            int nbTour = 1;
            foreach (Box box in args.Board.board)
            {
                if (box.CurrentPiece == Piece.Player1Red || box.CurrentPiece == Piece.Player2Red)
                {
                    Console.Write("   ");
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.Write(" ");
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.Write("   ");
                }
                else if (box.CurrentPiece == Piece.Player1Yellow || box.CurrentPiece == Piece.Player2Yellow)
                {
                    {
                        Console.Write("   ");
                        Console.BackgroundColor = ConsoleColor.Yellow;
                        Console.Write(" ");
                        Console.BackgroundColor = ConsoleColor.Black;
                        Console.Write("   ");
                    }
                }
                else Console.Write("       ");


                if (nbTour % 7 == 0)
                {
                    Console.WriteLine();
                    Console.WriteLine();
                    Console.WriteLine();
                }
                nbTour++;
            }
        }

        static void Menu(ref Player player1, ref Player player2, ref IRules rules)
        {

            Console.WriteLine("Bienvenue sur le puissance 4!\n\nNombre de joueurs (1 ou 2):");
            int nbPlayer = 0;
            while (nbPlayer == 0)
            {
                String choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        nbPlayer = 1;
                        break;
                    case "2":
                        nbPlayer = 2;
                        break;
                    default:
                        Console.WriteLine("Veuillez resaisir le nombre de joueurs compris entre 1 et 2:");
                        break;
                }
            }
            Console.WriteLine("Player 1 entrez votre pseudo:");
            player1 = new Human(Console.ReadLine());
            if(player1 is Human confp1)
            {
                confp1.choosing = OnChoosing;
            }
            if (nbPlayer == 2)
            {
                Console.WriteLine("Player 2 entrez votre pseudo:");
                player2 = new Human(Console.ReadLine());
                if (player1 is Human confp2)
                {
                    confp2.choosing = OnChoosing;
                }
            }
            else
            {
                Console.WriteLine("Choisissez le niveau de l'IA:\n1-Easy\n2-Medium\n3-Hard");
                int choiceIA = 0;
                while (choiceIA == 0)
                {
                    String choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            player2 = new EasyIA();
                            choiceIA++;
                            break;
                        case "2":
                            player2 = new MediumIA();
                            choiceIA++;
                            break;
                        case "3":
                            player2 = new HardIA();
                            choiceIA++;
                            break;
                        default:
                            Console.WriteLine("Veuillez resaisir le niveau de l'IA compris entre 1 et 3:");
                            break;
                    }
                }
            }
            Console.WriteLine("Choisissez le mode de jeu:\n1-Regular rules\n2-Evolution rules");
            int rulesChoice = 0;
            while (rulesChoice == 0)
            {
                String choice2 = Console.ReadLine();
                switch (choice2)
                {
                    case "1":
                        rules = new RegularRules(Piece.Player1);
                        rulesChoice++;
                        break;
                    case "2":
                        rules = new RegularRules(Piece.Player1);
                        rulesChoice++;
                        break;
                    default:
                        Console.WriteLine("Veuillez resaisir le mode de jeu:");
                        break;
                }
            }
        }

        static void Main(string[] args)
        {
            try
            {
                Puissance4Manager pm = new Puissance4Manager(new ScorePersistance("C:\\Users\\lelou\\malo\\malo\\cours\\"), new GamePersistent());
                Player? player1 = null;
                Player? player2 = null;
                IRules? rules = null;
                
                pm.BoardChanged += PrintBoard;
                pm.GameStart += (sender, args) => Console.WriteLine("La partie commence !");
                pm.GameOver += (sender, args) =>
                {
                    if (args.Winner == null)
                    {
                        Console.WriteLine("Egalité...");
                    }
                    else
                    {
                        Console.WriteLine($"La partie est terminée, {args.Winner.Pseudo} à gagné avec {args.Score} points.");
                    }
                };
                pm.InvalidMove += (sender, args) =>
                {
                    Console.WriteLine($"Choix du joueur {args.Player.Pseudo} de la colone {args.Column} invalide.");
                };
                pm.Player1Turn += (sender, args) =>
                {
                    Console.WriteLine($"{args.Player.Pseudo}({args.Piece}) c'est ton tour!");
                };
                pm.Player2Turn += (sender, args) =>
                {
                    Console.WriteLine($"{args.Player.Pseudo}({args.Piece}) c'est ton tour!");
                };
                pm.PlayerColumnChoice += (sender, args) =>
                {
                    Console.WriteLine($"{args.Human.Pseudo} entrez votre choix de colonne:");
                };
                pm.InvalidChoice += (sender, args) =>
                {
                    Console.WriteLine($"Veuillez resaisir une colonne valide:");
                };


                if (pm.GameManager is null)
                {
                    Menu(ref player1, ref player2, ref rules);
                    pm.NewGame(player1, player2, rules);
                }
                pm.StartGame();
                while (!(bool)pm.IsFinished) ;
                
                

            }
            catch (ArgumentException exception)
            {
                Console.WriteLine($"Erreur de configuration: {exception.Message}");
            }
           
        }
    }
}