using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ModelPuissance4;

namespace TestModel
{
    public class Player_UT
    {
        [Fact]
        public void TestPlayerIA()
        {
            Player player = new EasyIA();
            Player player2 = new MediumIA();
            Player player3 = new HardIA();
            Assert.Equal("IA", player.Pseudo);
            Assert.Equal("IA", player2.Pseudo);
            Assert.Equal("IA", player3.Pseudo);

        }
        //[Fact]
        //public void TestPlayerDefaultPseudo()
        //{
        //    Player player = new Human();
        //    Assert.Equal("Joueur 1", player.Pseudo);
        //    Player player2 = new Human();
        //    Assert.Equal("Joueur 2", player2.Pseudo);
        //}
        [Fact]
        public void TestPlayerInvalidPseudo()
        {
            Assert.Throws<ArgumentException>(() => new Human(""));
            Assert.Throws<ArgumentException>(() => new Human(null));
            Assert.Throws<ArgumentException>(() => new Human("   "));
        }

        [Theory]
        [InlineData("Malo",true,"Malo")]
        public void TestConstructorIA(string expectedPseudo, bool isValid, string pseudo)
        {
            if (!isValid)
            {
                Assert.Throws<ArgumentException>(() => new Human(pseudo));
                return;
            }
            else
            {
                Player p = new Human(expectedPseudo);
                Assert.Equal(expectedPseudo, p.Pseudo);
            }
        }
           

    }
}
