using Tyuiu.SerkovEA.Sprint7.Project.V0.Lib;

namespace Tyuiu.SerkovEA.Sprint7.Project.V0.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestStatistics()
        {
            DataService ds = new DataService();
            List<VideoClip> testClips = new List<VideoClip>
            {
                new VideoClip { Cost = 100, Duration = 10 },
                new VideoClip { Cost = 200, Duration = 20 }
            };

            Assert.AreEqual(300, ds.GetTotalCost(testClips));
            Assert.AreEqual(15, ds.GetAverageDuration(testClips));
            Assert.AreEqual(200, ds.GetMaxCost(testClips));
        }
    }
}