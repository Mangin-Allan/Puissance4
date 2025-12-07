namespace ModelPuissance4;

/// <summary>
/// Enumération représentant les différentes pièces du jeu.
/// </summary>
public enum Piece : byte
    {
        Unknown = 0,
        
        Player1 = 1, //0000 0001

        Player2 = 2, //0000 0010

        Red = 4, //0000 0100

        Yellow = 8 ,//0000 1000

        Bomb = 16,  //0001 0000

        Player1Red = Player1 | Red, 

        Player2Red = Player2 | Red, 

        Player1Yellow = Player1 | Yellow, 

        Player2Yellow = Player2 | Yellow, 
    }

