using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ModelPuissance4;

/// <summary>
/// Représente le plateau du jeu Puissance 4, constitué de cases (Box) où les pièces peuvent être placées.
/// </summary>
[DataContract, KnownType(typeof(Box))]
public class Board : INotifyPropertyChanged
{
    /// <summary>
    /// valeurs par défaut pour le plateau de jeu
    /// BoardHeight pour la hauteur du plateau
    /// BoardWidth pour la largeur du plateau
    /// </summary>
    public const int BOARDHEIGHT = 6;
    public const int BOARDWIDTH = 7;
    /// <summary>
    /// Tableau 2D représentant le plateau de jeu, où chaque case est une instance de la classe Box.
    /// </summary
    private Box[,] privateBoard { get; set; } = new Box[BOARDHEIGHT,BOARDWIDTH];

    /// <summary>
    /// Crée une copie du plateau de jeu, en créeant une copie de chaque case.
    /// </summary>
    public Box[,] board
    {
        get
        {
            Box[,] copy = new Box[BOARDHEIGHT, BOARDWIDTH];
            for (int l = 0; l < BOARDHEIGHT; l++)
            {
                for (int r = 0; r < BOARDWIDTH; r++)
                {
                    copy[l,r] = privateBoard[l,r].Copy();
                }
            }
            return copy;
        }
    }

    /// <summary>
    /// Le getter renvoie le plateau sous forme de liste à 1 dimention.
    /// Le setter remplace les pièces du plateau par celles pasé en paramètre.
    /// </summary>
    [DataMember]
    public List<Box> FlatBoard
    {
        get { 
            List<Box> flatBoard = new List<Box>();
            for(int l = 0; l < BOARDHEIGHT; l++)
            {
                for(int r = 0; r < BOARDWIDTH; r++)
                {
                    flatBoard.Add(privateBoard[l,r].Copy());
                }
            }

            return flatBoard;
        }
        set
        {
            privateBoard = new Board().privateBoard;
            foreach (Box box in value)
            {
                
                
                privateBoard[box.PositionX, box.PositionY].ChangeState(box.CurrentPiece);
                
            }
        }
    }

    /// <summary>
    /// Renvoie le nombre de ligne du plateau.
    /// </summary>
    public int numberRow => privateBoard.GetLength(0);
    /// <summary>
    /// Renvoie le nombre de colones du plateau.
    /// </summary>
    public int numberColumns => privateBoard.GetLength(1);


    /// <summary>
    /// Implémentation de INotifyPropertyChanged
    /// Un notification de du paramètre FlatBoard est envoyer à chaque changement du plateau
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    void OnPropertyChanged([CallerMemberName] string propertyName = "")
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /// <summary>
    /// Constructeur de la classe Board.
    /// Chaque case du plateau est initialisée avec une nouvelle instance de la classe Box.
    /// </summary>

    public Board()
    {
        for (int row = 0; row < BOARDHEIGHT; row++)
        {
            for (int column = 0; column < BOARDWIDTH; column++)
            {
                privateBoard[row, column] = new Box(row, column);
            }
        }
    }
    /// <summary>
    /// Ajoute une piece au board avec la colonne choisit 
    /// </summary>
    /// <param name="column"></param>colonne où est ajouté la piece
    /// <param name="piece"></param>couleur et propriètaire de la piece joué 
    /// <returns></returns>
    public int AddPiece(int column, Piece piece)
    {
        for (int row = BOARDHEIGHT - 1; row >= 0; row--)
        {
            if (!privateBoard[row, column].Full)
            {
                privateBoard[row, column].ChangeState(piece);
                OnPropertyChanged(nameof(FlatBoard));
                return row;
            }

        }

        return -1;
    }
    /// <summary>
    /// Indexeur qui permet d'accéder à une case du plateau en utilisant ses coordonnées (ligne, colonne).
    /// </summary>
    /// <param name="ligne">Ligne du tableau a accéder</param>
    /// <param name="colonne">Colonne du tableau a accéder</param>
    /// <returns>Le contenu de la case spécifiée.</returns>

    public Box this[int row, int column]
    {
        get
        {
            if (row < 0 || row >= BOARDHEIGHT || column < 0 || column >= BOARDWIDTH)
            {
                throw new IndexOutOfRangeException("Index hors limites du tableau.");
            }
            return privateBoard[row, column];
        }
        set
        {
            if (row < 0 || row >= BOARDHEIGHT || column < 0 || column >= BOARDWIDTH)
            {
                throw new IndexOutOfRangeException("Index hors limites du tableau.");
            }
            privateBoard[row, column] = value;
        }
    }
    /// <summary>
    /// Vérifie si le plateau est plein.
    /// </summary>
    /// <returns>true si le plateau est plein, sinon false.</returns>
    public bool IsFull()
    {
        int numberColumn = BOARDWIDTH;

        for (int column = 0; column < numberColumn; column++)
        {
            if (!privateBoard[0, column].Full)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Retire une pièce d'une colonne donnée du plateau.
    /// </summary>
    /// <param name="colonne"> La colonne d'où retirer la pièce.</param>
    /// <returns>la ligne où la pièce a été retirée, ou null si la colonne est vide.</returns>
    public int? RemovePiece(int column)
    {
        for (int row = 0; row <= BOARDHEIGHT; row++)
        {
            if (privateBoard[row, column].Full)
            {
                privateBoard[row, column].ChangeState(privateBoard[row, column].CurrentPiece);
                return row;
            }
        }
        return null;
    }
    /// <summary>
    /// Fonction de conversion en chaîne de caractères pour afficher le plateau.
    /// </summary>
    /// <return>Le plateau sous forme de chaîne de caractères.</return>

    public override string ToString()
    {
        StringBuilder printBoard = new StringBuilder();
        int numberRound = 1;
        foreach (Box box in privateBoard)
        {
            if (box.CurrentPiece == Piece.Red) printBoard.Append(" X ");
            else if (box.CurrentPiece == Piece.Yellow) printBoard.Append(" O ");
            else printBoard.Append(" - ");
            if (numberRound%7 ==0) printBoard.Append(Environment.NewLine);
            numberRound++;
            
        }
        return printBoard.ToString();
    }
}

