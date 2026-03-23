using NuGet.Frameworks;

namespace TDD_Project.Test
{
    public class Tests
    {
        //[SetUp]
        //public void Setup()
        //{
        //}

        [Test]
        public void Rotate_ShouldReturnPointEast_WhenPassedNorthAndRight()
        {
            Compass compass = new Compass();
            Point result = compass.Rotate(Point.North, Direction.Right);


            Assert.That(result, Is.EqualTo(Point.East));
        }
        [Test]
        public void Rotate_MultipleAssertionsForRight()
        {
            Compass compass = new Compass();
            Point result1 = compass.Rotate(Point.North, Direction.Right);
            Point result2 = compass.Rotate(Point.East, Direction.Right);
            Point result3 = compass.Rotate(Point.South, Direction.Right);
            Point result4 = compass.Rotate(Point.West, Direction.Right);

            Assert.Multiple(() =>
            {
                Assert.That(result1, Is.EqualTo(Point.East));
                Assert.That(result2, Is.EqualTo(Point.South));
                Assert.That(result3, Is.EqualTo(Point.West));
                Assert.That(result4, Is.EqualTo(Point.North));

            });

        }
        [Test]
        public void Rotate_MultipleAssertionsForLeft()
        {
            Compass compass = new Compass();
            Point result1 = compass.Rotate(Point.North, Direction.Left);
            Point result2 = compass.Rotate(Point.East, Direction.Left);
            Point result3 = compass.Rotate(Point.South, Direction.Left);
            Point result4 = compass.Rotate(Point.West, Direction.Left);

            Assert.Multiple(() =>
            {
                Assert.That(result1, Is.EqualTo(Point.West));
                Assert.That(result2, Is.EqualTo(Point.North));
                Assert.That(result3, Is.EqualTo(Point.East));
                Assert.That(result4, Is.EqualTo(Point.South));

            });
        }
        [Test]
        public void ReverseString_ShouldReverseString()
        {
            var manipulator = new StringManipulator();
            string result = manipulator.ReverseString("hello");

            Assert.That(result, Is.EqualTo("olleh"));
        }
        [Test]
        public void IsPalindrome_ShouldCheckIfPalindrome()
        {
            var manipulator = new StringManipulator();
            bool result = manipulator.IsPalindrome("racecar");

            Assert.That(result, Is.EqualTo(true));
        }
        [Test]
        public void FindLongestWords_ShouldFindLongestWord()
        {
            var analyser = new WordAnalyser();
            string input = "In the middle of the night";
            
            List<string> result = analyser.FindLongestWords(input);
            
            Assert.That(result, Does.Contain("middle"));
                        
        }
        [Test]
        public void CalculateLetterFrequency_ShouldCalculateLetterFrequency()
        {
            var analyser = new WordAnalyser();
            string input = "In the middle of the night";

            var result = analyser.CalculateLetterFrequency(input);

            Assert.That(result['1'], Is.EqualTo(3));
            

        }
    }
}