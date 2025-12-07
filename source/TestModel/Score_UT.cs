using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using ModelPuissance4;

namespace TestModel
{
    public class Score_UT
    {
        [Fact]
        public void testEquality()
        {
            Score s1 = new Score(5, "Player1");
            Score s2 = s1;
            Score s3 = new Score(s2);
            Score s4 = new Score(105,null);

            Assert.True(s1.Equals(s2));
            Assert.True(s1.Equals(s3));
            Assert.Equal("Unknown",s4.Player);
        }
    }
}
