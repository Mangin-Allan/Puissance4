using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModelPuissance4;

namespace TestModel
{
    public class ScoreBoard_UT
    {

        [Fact]
        public void TestAddingScores()
        {
            int tailleMax = 2;
            Score score;
            List<Score> listScore = new List<Score>();
            ScoreBoard scoreBoard = new ScoreBoard(tailleMax);

            Assert.NotNull(scoreBoard);
            Assert.Equal(tailleMax, scoreBoard.NbScoreMax);

            score = new Score(4, "Player1");
            listScore.Add(score);
            scoreBoard.AddScore(score);
            Assert.Equal(score, scoreBoard.HighScore[0]);
            Assert.Equal(score, scoreBoard.LastScore[0]);

            Score[] scores = { new Score(2, "Player2"), new Score(1, "Player3"), new Score(6, "Player4") };
            int[,] highScoreExcepted = { { 0, 1 }, { 0, 1 }, {3, 0}};
            for (int i = 0; i < scores.Length; i++)
            {
                listScore.Add(scores[i]);
                scoreBoard.AddScore(scores[i]);
                Assert.Equal(listScore[highScoreExcepted[i,0]], scoreBoard.HighScore[0]);
                Assert.Equal(listScore[highScoreExcepted[i,1]], scoreBoard.HighScore[1]);
                Assert.Equal(listScore[i+1], scoreBoard.LastScore[0]);
                Assert.Equal(listScore[i], scoreBoard.LastScore[1]);
            }
        }

        [Fact]
        public void TestAddingRawScore()
        {
            int tailleMax = 2;
            List<int> listScorePoint = new List<int>();
            List<string> listScoreName = new List<string>();
            ScoreBoard scoreBoard = new ScoreBoard(tailleMax);

            Assert.NotNull(scoreBoard);
            Assert.Equal(tailleMax, scoreBoard.NbScoreMax);

            listScorePoint.Add(4);
            listScoreName.Add("Player1");
            scoreBoard.AddScore(4, "Player1");
            Assert.True(listScoreName[0] == scoreBoard.HighScore[0].Player && listScorePoint[0] == scoreBoard.HighScore[0].Points);
            Assert.True(listScoreName[0] == scoreBoard.LastScore[0].Player && listScorePoint[0] == scoreBoard.LastScore[0].Points);


            int[] points = { 2, 1, 6 };
            string[] names = { "Player2", "Player3", "Player4" };
            int[,] highScoreExcepted = { { 0, 1 }, { 0, 1 }, { 3, 0 } };
            for (int i = 0; i < points.Length; i++)
            {
                listScorePoint.Add(points[i]);
                listScoreName.Add(names[i]);
                scoreBoard.AddScore(points[i], names[i]);
                Assert.True(listScoreName[highScoreExcepted[i, 0]] == scoreBoard.HighScore[0].Player && listScorePoint[highScoreExcepted[i, 0]] == scoreBoard.HighScore[0].Points);
                Assert.True(listScoreName[highScoreExcepted[i, 1]] == scoreBoard.HighScore[1].Player && listScorePoint[highScoreExcepted[i, 1]] == scoreBoard.HighScore[1].Points);
                Assert.True(listScoreName[i+1] == scoreBoard.LastScore[0].Player && listScorePoint[i+1] == scoreBoard.LastScore[0].Points);
                Assert.True(listScoreName[i] == scoreBoard.LastScore[1].Player && listScorePoint[i] == scoreBoard.LastScore[1].Points);
            }
        }
    }
}
