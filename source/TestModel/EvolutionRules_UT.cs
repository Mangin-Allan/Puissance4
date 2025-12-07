using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using ModelPuissance4;
using System.Collections;

namespace TestModel
{
    public class EvolutionRules_UT
    {
        
        [Fact]
        public void TestNextMove()
        {
            IRules regle = new EvolutionRules(Piece.Player1);

            for (int i = 0; i < 10; i++)
            {
                Piece pi = regle.NextMove();
                Assert.Equal(Piece.Player1, (pi & Piece.Player1));
                pi = regle.NextMove();
                Assert.Equal(Piece.Player2, (pi & Piece.Player2));
            }
        }

        public class TestDataEvolution : IEnumerable<object[]>
        {
            private Board boardOnePiece()
            {
                Board board = new Board();
                board.AddPiece(0, Piece.Yellow);
                return board;
            }
            private Board boardRow()
            {
                Board board = new Board();
                board.AddPiece(0, Piece.Yellow);
                board.AddPiece(1, Piece.Yellow);
                board.AddPiece(2, Piece.Yellow);
                board.AddPiece(3, Piece.Yellow);
                return board;
            }
            private Board boardColumn()
            {
                Board board = new Board();
                board.AddPiece(0, Piece.Yellow);
                board.AddPiece(0, Piece.Yellow);
                board.AddPiece(0, Piece.Yellow);
                board.AddPiece(0, Piece.Yellow);
                return board;
            }
            private Board boardDiagonal()
            {
                Board board = new Board();
                board.AddPiece(1, Piece.Red);
                board.AddPiece(2, Piece.Red);
                board.AddPiece(2, Piece.Red);
                board.AddPiece(3, Piece.Red);
                board.AddPiece(3, Piece.Red);
                board.AddPiece(3, Piece.Red);
                board.AddPiece(0, Piece.Yellow);
                board.AddPiece(1, Piece.Yellow);
                board.AddPiece(2, Piece.Yellow);
                board.AddPiece(3, Piece.Yellow);
                return board;
            }
            public IEnumerator<object[]> GetEnumerator()
            {
                yield return new object[] { boardOnePiece(), 5, 0, false };
                yield return new object[] { boardRow(), 5, 0, true };
                yield return new object[] { boardColumn(), 2, 0, true };
                yield return new object[] { boardDiagonal(), 4, 1, true };

            }

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }

        [Theory]
        [ClassData(typeof(TestDataEvolution))]
        public void TestVerifyEvolution(Board board, int ligne, int colonne, bool sucess)
        {
            EvolutionRules r = new EvolutionRules(Piece.Yellow);
            if (sucess) Assert.True(r.Verify(board, board[ligne, colonne]));
            else Assert.False(r.Verify(board, board[ligne, colonne]));
        }
    }
}

