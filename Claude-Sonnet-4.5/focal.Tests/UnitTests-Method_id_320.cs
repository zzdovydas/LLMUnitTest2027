using Xunit;

namespace focal.Tests
{
    public class Method_id_320Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNegativeNumberReturnsFalse() { int number = -1; bool result = Method_id_320.IsPerfectSquare(number); Assert.False(result); }
[Fact] internal void TestZeroReturnsTrueAsPerfectSquare() { int number = 0; bool result = Method_id_320.IsPerfectSquare(number); Assert.True(result); }
[Fact] internal void TestOneReturnsTrueAsPerfectSquare() { int number = 1; bool result = Method_id_320.IsPerfectSquare(number); Assert.True(result); }
[Fact] internal void TestFourReturnsTrueAsPerfectSquare() { int number = 4; bool result = Method_id_320.IsPerfectSquare(number); Assert.True(result); }
[Fact] internal void TestNineReturnsTrueAsPerfectSquare() { int number = 9; bool result = Method_id_320.IsPerfectSquare(number); Assert.True(result); }
[Fact] internal void TestSixteenReturnsTrueAsPerfectSquare() { int number = 16; bool result = Method_id_320.IsPerfectSquare(number); Assert.True(result); }
[Fact] internal void TestTwentyFiveReturnsTrueAsPerfectSquare() { int number = 25; bool result = Method_id_320.IsPerfectSquare(number); Assert.True(result); }
[Fact] internal void TestTwoReturnsFalseNotPerfectSquare() { int number = 2; bool result = Method_id_320.IsPerfectSquare(number); Assert.False(result); }
[Fact] internal void TestThreeReturnsFalseNotPerfectSquare() { int number = 3; bool result = Method_id_320.IsPerfectSquare(number); Assert.False(result); }
[Fact] internal void TestFiveReturnsFalseNotPerfectSquare() { int number = 5; bool result = Method_id_320.IsPerfectSquare(number); Assert.False(result); }
[Fact] internal void TestEightReturnsFalseNotPerfectSquare() { int number = 8; bool result = Method_id_320.IsPerfectSquare(number); Assert.False(result); }
[Fact] internal void TestLargeNegativeNumberReturnsFalse() { int number = -100; bool result = Method_id_320.IsPerfectSquare(number); Assert.False(result); }
[Fact] internal void TestLargePerfectSquareReturnsTrue() { int number = 10000; bool result = Method_id_320.IsPerfectSquare(number); Assert.True(result); }
[Fact] internal void TestLargeNonPerfectSquareReturnsFalse() { int number = 10001; bool result = Method_id_320.IsPerfectSquare(number); Assert.False(result); }

    }
}
