using Xunit;

namespace focal.Tests
{
    public class Method_id_371Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestIsSquareRootPerfectSquare() { BigInteger number = 25; BigInteger root = 5; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestIsSquareRootAtLowerBoundary() { BigInteger number = 49; BigInteger root = 7; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestIsSquareRootAtUpperBoundary() { BigInteger number = 49 + 7 + 7; BigInteger root = 7; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestIsSquareRootInsideRange() { BigInteger number = 26; BigInteger root = 5; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestIsSquareRootBelowLowerBoundary() { BigInteger number = 24; BigInteger root = 5; bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestIsSquareRootAboveUpperBoundary() { BigInteger number = 36; BigInteger root = 5; bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestIsSquareRootWithZeroRootNumberZero() { BigInteger number = 0; BigInteger root = 0; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestIsSquareRootWithZeroRootNumberPositive() { BigInteger number = 1; BigInteger root = 0; bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestIsSquareRootWithZeroRootNumberNegative() { BigInteger number = -1; BigInteger root = 0; bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestIsSquareRootWithOneRootNumberOne() { BigInteger number = 1; BigInteger root = 1; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestIsSquareRootWithOneRootNumberTwo() { BigInteger number = 2; BigInteger root = 1; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestIsSquareRootWithOneRootNumberThree() { BigInteger number = 3; BigInteger root = 1; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestIsSquareRootWithOneRootNumberFour() { BigInteger number = 4; BigInteger root = 1; bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestIsSquareRootWithNegativeRootAndNumberMatchSquare() { BigInteger number = 25; BigInteger root = -5; bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestIsSquareRootWithNegativeRootAndNumberNegative() { BigInteger number = -10; BigInteger root = -3; bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestIsSquareRootWithLargeNumbersPerfectSquare() { BigInteger root = BigInteger.Parse("123456789012345"); BigInteger number = root * root; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestIsSquareRootWithLargeNumbersInsideRange() { BigInteger root = BigInteger.Parse("987654321098765"); BigInteger number = root * root + 1; bool result = Method_id_371.IsSquareRoot(number, root); Assert.True(result); }
[Fact] public void TestIsSquareRootWithLargeNumbersOutsideRangeLow() { BigInteger root = BigInteger.Parse("500000000000000"); BigInteger number = root * root - 1; bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }
[Fact] public void TestIsSquareRootWithLargeNumbersOutsideRangeHigh() { BigInteger root = BigInteger.Parse("600000000000000"); BigInteger number = root * root + root + root + 1; bool result = Method_id_371.IsSquareRoot(number, root); Assert.False(result); }

    }
}
