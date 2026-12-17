using Xunit;

namespace focal.Tests
{
    public class Method_id_317Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroReturnsTrue() { Arrange: int number = 0; Act: bool result = Method_id_317.IsNarcissistic(number); Assert: Xunit.Assert.True(result); }
[Fact] public void TestSingleDigitNarcissisticReturnsTrue() { Arrange: int number = 7; Act: bool result = Method_id_317.IsNarcissistic(number); Assert: Xunit.Assert.True(result); }
[Fact] public void TestThreeDigitNarcissistic153ReturnsTrue() { Arrange: int number = 153; Act: bool result = Method_id_317.IsNarcissistic(number); Assert: Xunit.Assert.True(result); }
[Fact] public void TestThreeDigitNarcissistic370ReturnsTrue() { Arrange: int number = 370; Act: bool result = Method_id_317.IsNarcissistic(number); Assert: Xunit.Assert.True(result); }
[Fact] public void TestFourDigitNarcissistic8208ReturnsTrue() { Arrange: int number = 8208; Act: bool result = Method_id_317.IsNarcissistic(number); Assert: Xunit.Assert.True(result); }
[Fact] public void TestNonNarcissisticReturnsFalse() { Arrange: int number = 123; Act: bool result = Method_id_317.IsNarcissistic(number); Assert: Xunit.Assert.False(result); }
[Fact] public void TestLargeNonNarcissisticReturnsFalse() { Arrange: int number = 1000; Act: bool result = Method_id_317.IsNarcissistic(number); Assert: Xunit.Assert.False(result); }
[Fact] public void TestNegativeNumberReturnsFalse() { Arrange: int number = -153; Act: bool result = Method_id_317.IsNarcissistic(number); Assert: Xunit.Assert.False(result); }

    }
}
