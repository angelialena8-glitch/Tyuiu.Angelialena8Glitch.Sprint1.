using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.Angelialena8Glitch.Sprint1.Task15.V15.Lib;

namespace Tyuiu.Angelialena8Glitch.Sprint1.Task15.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculateTest()
        {
            int res = DataService.Calculate();
            int wait = 24;
            Assert.AreEqual(wait, res);
        }
    }
}