
using System.Runtime.Serialization;

namespace ModelPuissance4;

[DataContract]
public struct Box
{
    /// <summary>
    /// La piece contenu dans la cellule, null si vide
    /// </summary>
    [DataMember]
    public Piece? CurrentPiece {  get; private set; }

    /// <summary>
    /// Propriété true si la cellule a une piece, false si elle n'en a pas
    /// </summary>
    public bool Full => CurrentPiece.HasValue;

    /// <summary>
    /// Position x de la grille dans la quel il a était instancié
    /// </summary>
    [DataMember]
    public int PositionX { get; private init; }

    /// <summary>
    /// Position y de la grille dans la quel il a était instancié
    /// </summary>
    [DataMember]
    public int PositionY { get; private init; }

    /// <summary>
    /// constructeur de Box avec une piece vide par default
    /// </summary>
    /// <param name="PositionX">La position X de la piece</param>
    /// <param name="PositionY">La position Y de la piece</param>
    public Box(int PositionX, int PositionY)
    {
        this.PositionX = PositionX;
        this.PositionY = PositionY;
        CurrentPiece = null;
    }

    /// <summary>
    /// contructeur utilisé pour la copie d'une Box
    /// </summary>
    /// <param name="PositionX">La position X de la piece</param>
    /// <param name="PositionY">La position Y de la piece</param>
    /// <param name="CurrentPiece">La piece contenu dans la cellule</param>
    private Box(int PositionX, int PositionY, Piece? CurrentPiece)
    {
        this.PositionX = PositionX;
        this.PositionY = PositionY;
        this.CurrentPiece = CurrentPiece;
    }
    
    /// <summary>
    /// Renvoie une copie de la Box sur laquelle la fonctione est appelé
    /// </summary>
    /// <returns>Copie de la Box</returns>
    public Box Copy()
    {
        return new Box(PositionX, PositionY, CurrentPiece);
    }

    /// <summary>
    /// Remplis la cellule avec la pièce en paramètre, si on lui donne null il la vide
    /// </summary>
    /// <param name="piece"> La piece à remplir, ou null si on veut vider la cellule
    /// <returns>true si on remplis la cellule sinon false </returns>
    public bool ChangeState(Piece? piece)
    {
        if (Full)
        {
            CurrentPiece = null;
            return false;
        }
        CurrentPiece = piece;
        return true;
    }

    /// <summary>
    /// Fonction de conversion en chaîne de caractères d'une cellule
    /// </summary>
    /// <returns> la chaine de caractères</returns>
    public override string ToString()
    {
        if (!Full)
        {
            return ".";
        }
        else if ((CurrentPiece & Piece.Red) == ModelPuissance4.Piece.Red)
        {
            return "R";
        }
        else if ((CurrentPiece & Piece.Yellow) == ModelPuissance4.Piece.Yellow)
        {
            return "Y";
        }
        return "?";
    }

}

