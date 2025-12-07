using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModelPuissance4;
using static TestModel.RegularRules_UT;

namespace TestModel
{
    public class MediumIA_UT
    {
        public class TestDataIA : IEnumerable<object[]>
        {
            private Board boardRow()
            {
                Board board = new Board();
                board.AddPiece(0, Piece.Player1Yellow);
                board.AddPiece(1, Piece.Player1Yellow);
                board.AddPiece(2, Piece.Player1Yellow);
                return board;
            }
            private Board boardColumn()
            {
                Board board = new Board();
                board.AddPiece(0, Piece.Player1Yellow);
                board.AddPiece(0, Piece.Player1Yellow);
                board.AddPiece(0, Piece.Player1Yellow);
                return board;
            }
            public IEnumerator<object[]> GetEnumerator()
            {
                yield return new object[] { boardRow(), 3 };
                yield return new object[] { boardColumn(), 0 };

            }

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }
        [Theory]
        [ClassData(typeof(TestDataIA))]
        public void TestChooseColumn(Board board, int colonne)
        {
            MediumIA ia = new MediumIA();
            RegularRules rules = new RegularRules(Piece.Player1Yellow);
            Assert.Equal(ia.ChooseColumn(board,rules),colonne);
        }
    }
}
