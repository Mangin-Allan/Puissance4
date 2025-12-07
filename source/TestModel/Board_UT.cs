using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModelPuissance4;

namespace TestModel
{
    public class Board_UT
    {
        [Fact]
        public void TestBoardCreation()
        {
            Board board = new Board();
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    Assert.True(board[i, j].PositionX == i && board[i, j].PositionY == j);
                }
            }
        }

        [Fact]
        public void TestAddPiece()
        {
            Board board = new Board();
            Board board2 = new Board();
            for (int i = board.numberRow-1; i >= 0; i--)
            {
                for (int j = 0; j < board.numberColumns; j++)
                {
                    board.AddPiece(j, Piece.Player1Red);
                    Assert.True(board[i, j].CurrentPiece == Piece.Player1Red);

                    board2.AddPiece(j, Piece.Player2Yellow);
                    Assert.Equal(Piece.Player2Yellow, board2[i, j].CurrentPiece);

                    if(i == board.numberRow-1 && j == board.numberColumns)
                        Assert.False(board.IsFull());
                }

            }
            Assert.True(board.IsFull());
            
        }

    }
}