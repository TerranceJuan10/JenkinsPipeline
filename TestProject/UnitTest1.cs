using NUnit.Framework;

namespace TestProject
{
    [TestFixture]
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
            // Optional setup code before each test
        }

        [Test]
        public void Test1()
        {
            Assert.True(true); // Forces the test to pass
        }
    }
}
