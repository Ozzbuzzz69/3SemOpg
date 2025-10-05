
using _3SemOpg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3SemOpg.Tests
{
    [TestClass()]
    public class TrophyTests
    {
        [TestMethod()]
        public void ToStringTest()
        {
            
            var trophy = new Trophy { Id = 1, Competition = "Soccer", Year = 2022 };
            var expected = "1: Soccer - 2022";


            var result = trophy.ToString();


            Assert.AreEqual(expected, result);
        }
        [TestMethod()]
        public void Competition_TooShort_ThrowsArgumentException()
        {
            var trophy = new Trophy();
            Assert.ThrowsException<ArgumentException>(() => trophy.Competition = "AB");
        }
        [TestMethod()]
        public void Competition_Null_ThrowsArgumentNullException()
        {
            var trophy = new Trophy();
            Assert.ThrowsException<ArgumentNullException>(() => trophy.Competition = null);
        }
        [TestMethod()]
        public void Year_TooLow_ThrowsArgumentOutOfRangeException()
        {
            var trophy = new Trophy();
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => trophy.Year = 1969);
        }
        [TestMethod()]
        public void Year_TooHigh_ThrowsArgumentOutOfRangeException()
        {
            var trophy = new Trophy();
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => trophy.Year = 2026);
        }
    }
}