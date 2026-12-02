using System.Linq;
using Advent2018.Solutions;
using Advent2018.Utilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Advent2018.Tests
{
    [TestClass]
    public class Day17Tests
    {
        private Day17 _day;

        [TestInitialize]
        public void TestInitialize()
        {
            _day = new Day17();
        }

        private readonly string[] _sample = [
            "x=495, y=2..7",
            "y=7, x=495..501",
            "x=501, y=3..7",
            "x=498, y=2..4",
            "x=506, y=1..2",
            "x=498, y=10..13",
            "x=504, y=10..13",
            "y=13, x=498..504"
            ];

        private readonly string[] _input = FileReader.ReadFile("day17.txt");


        [TestMethod]
        public void Part1Sample()
        {
            Assert.AreEqual(57, _day.Part1(_sample));
        }

        [TestMethod]
        public void Part1()
        {
            Assert.AreEqual(30737, _day.Part1(_input));
        }

        [TestMethod]
        public void Part2Sample()
        {
            Assert.AreEqual(29, _day.Part2(_sample));
        }

        [TestMethod]
        public void Part2()
        {
            Assert.AreEqual(24699, _day.Part2(_input));
        }
    }
}
