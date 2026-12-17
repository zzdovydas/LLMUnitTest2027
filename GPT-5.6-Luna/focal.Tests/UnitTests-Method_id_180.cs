using Xunit;

namespace focal.Tests
{
    public class Method_id_180Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestZeroReturnsOne() { // Arrange
            int number = 0;

            // Act
            double result = Method_id_180.GetFactorial(number);

            // Assert
            Assert.Equal(1d, result);
        }
[Fact] void TestPositiveNumberReturnsFactorial() { // Arrange
            int number = 5;

            // Act
            double result = Method_id_180.GetFactorial(number);

            // Assert
            Assert.Equal(120d, result);
        }
[Fact] void TestNegativeNumberReturnsOne() { // Arrange
            int number = -1;

            // Act
            double result = Method_id_180.GetFactorial(number);

            // Assert
            Assert.Equal(1d, result);
        }
[Fact] void TestOneReturnsOne() { // Arrange
            int number = 1;

            // Act
            double result = Method_id_180.GetFactorial(number);

            // Assert
            Assert.Equal(1d, result);
        }
[Fact] void TestLargeNumberReturnsPositiveInfinity() { // Arrange
            int number = 171;

            // Act
            double result = Method_id_180.GetFactorial(number);

            // Assert
            Assert.Equal(double.PositiveInfinity, result);
        }

    }
}
