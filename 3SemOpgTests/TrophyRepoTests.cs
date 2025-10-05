using Microsoft.VisualStudio.TestTools.UnitTesting;
using _3SemOpg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace _3SemOpg.Tests
{
    [TestClass()]
    public class TrophyRepoTests
    {
        private TrophyRepo _repo;
        [TestInitialize]
        public void Setup()
        {
            _repo = new TrophyRepo();
            _repo.Add(new Trophy { Competition = "Test Competition", Year = 2022 });
            _repo.Add(new Trophy { Competition = "Another Competition", Year = 2021 });
            _repo.Add(new Trophy { Competition = "Sample Competition", Year = 2020 });
            _repo.Add(new Trophy { Competition = "League", Year = 2019 });
        }
        [TestMethod]
        public void GetTest()
        {
            IEnumerable<Trophy> trophies = _repo.Get();
            Assert.AreEqual(4, trophies.Count());
            Assert.AreEqual("Test Competition", trophies.First().Competition);

            IEnumerable<Trophy> competetionSorted = _repo.Get(orderBy: "competition_asc");
            Assert.AreEqual("Another Competition", competetionSorted.First().Competition);

            IEnumerable<Trophy> yearSorted = _repo.Get(orderBy: "year_desc");
            Assert.AreEqual(2022, yearSorted.First().Year);


        }

        [TestMethod()]
        public void GetByIdTest()
        {
            Assert.IsNotNull(_repo.GetById(1));
            Assert.IsNull(_repo.GetById(999));
        }

        [TestMethod()]
        public void AddTest()
        {
            Trophy newTrophy = new Trophy { Competition = "Skibbidy", Year = 2023 };
            Assert.AreEqual(5, _repo.Add(newTrophy).Id);
            Assert.AreEqual(5, _repo.Get().Count());
        }

        [TestMethod()]
        public void RemoveTest()
        {
            Assert.IsNull(_repo.Remove(999));
            Assert.AreEqual(1, _repo.Remove(1)?.Id);
            Assert.AreEqual(3, _repo.Get().Count());
        }

        [TestMethod()]
        public void UpdateTest()
        {
            Assert.AreEqual(4, _repo.Get().Count());
            Trophy TT = new() { Competition = "Lalevargo", Year = 2024 };
            Assert.IsNull(_repo.Update(999, TT));
            Assert.AreEqual(1, _repo.Update(1, TT)?.Id);
            Assert.AreEqual(4, _repo.Get().Count());

        }


    }
}