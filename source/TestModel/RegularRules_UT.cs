using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModelPuissance4;

namespace TestModel
{
    public class RegularRules_UT
    {
       
        [Fact]
        public void TestNextMove()
        {
            IRules regle = new RegularRules(Piece.Player1);

            Assert.Equal(Piece.Player1Yellow, regle.NextMove());
            Assert.Equal(Piece.Player2Red, regle.NextMove());
            for(int i = 0; i < 10; i++)
            {
                Assert.Equal(Piece.Player1Yellow, regle.NextMove());
                Assert.Equal(Piece.Player2Red, regle.NextMove());
            }
        }

        public class TestData : IEnumerable<object[]>
        {
            private Board emptyBoard()
            {
                return new Board();
            }
            private Board unepiece()
            {
                Board b = new Board();
                b.AddPiece(0, Piece.Player1Yellow);
                return b;
            }
            private Board uneligne()
            {
                Board b = new Board();
                b.AddPiece(0, Piece.Player1Yellow);
                b.AddPiece(1, Piece.Player1Yellow);
                b.AddPiece(2, Piece.Player1Yellow);
                b.AddPiece(3, Piece.Player1Yellow);
                return b;
            }
            private Board unecolonne()
            {
                Board b = new Board();
                b.AddPiece(0, Piece.Player1Yellow);
                b.AddPiece(0, Piece.Player1Yellow);
                b.AddPiece(0, Piece.Player1Yellow);
                b.AddPiece(0, Piece.Player1Yellow);
                return b;
            }
            private Board unediagonal()
            {
                Board b = new Board();
                b.AddPiece(1, Piece.Player2Red);
                b.AddPiece(2, Piece.Player2Red);
                b.AddPiece(2, Piece.Player2Red);
                b.AddPiece(3, Piece.Player2Red);
                b.AddPiece(3, Piece.Player2Red);
                b.AddPiece(3, Piece.Player2Red);
                b.AddPiece(0, Piece.Player1Yellow);
                b.AddPiece(1, Piece.Player1Yellow);
                b.AddPiece(2, Piece.Player1Yellow);
                b.AddPiece(3, Piece.Player1Yellow);
                return b;
            }
            public IEnumerator<object[]> GetEnumerator()
            {
                yield return new object[] {emptyBoard(),0,0,false};
                yield return new object[] { unepiece(),5,0, false };
                yield return new object[] { uneligne(), 5, 0, true };
                yield return new object[] { unecolonne(), 2, 0, true };
                yield return new object[] { unediagonal(), 4, 1, true };

            }

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }

        [Theory]
        [ClassData(typeof(TestData))]
        public void TestVerify(Board board,int ligne, int colonne, bool sucess)
        {
            RegularRules r = new RegularRules(Piece.Player1Yellow);
            if (sucess) Assert.True(r.Verify(board, board[ligne,colonne]));
            else Assert.False(r.Verify(board, board[ligne, colonne]));
        }
    }
}
