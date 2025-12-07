using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModelPuissance4;

namespace TestModel
{
    public class Human_UT
    {
        [Fact]
        public void TestPlayerDefaultPseudo()
        {
            Player player = new Human();
            Assert.Equal("Joueur 1", player.Pseudo);
            Player player2 = new Human();
            Assert.Equal("Joueur 2", player2.Pseudo);
        }
    }
}
