using Xunit;

namespace focal.Tests
{
    public class Method_id_463Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNumberLessThanTwoReturnsFalse() { int number = 1; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestNumberZeroReturnsFalse() { int number = 0; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestNegativeNumberReturnsFalse() { int number = -5; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestNumberTwoReturnsTrue() { int number = 2; bool result = Method_id_463.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestNumberThreeReturnsTrue() { int number = 3; bool result = Method_id_463.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestNumberFourReturnsFalse() { int number = 4; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestNumberFiveReturnsTrue() { int number = 5; bool result = Method_id_463.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestNumberSixReturnsFalse() { int number = 6; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestNumberSevenReturnsTrue() { int number = 7; bool result = Method_id_463.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestNumberNineReturnsFalse() { int number = 9; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestNumberElevenReturnsTrue() { int number = 11; bool result = Method_id_463.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestNumberFifteenReturnsFalse() { int number = 15; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestNumberSeventeenReturnsTrue() { int number = 17; bool result = Method_id_463.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestNumberTwentyFiveReturnsFalse() { int number = 25; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] internal void TestLargePrimeNumberReturnsTrue() { int number = 97; bool result = Method_id_463.CheckNumber(number); Assert.True(result); }
[Fact] internal void TestLargeCompositeNumberReturnsFalse() { int number = 100; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }

    }
}
