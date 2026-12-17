using Xunit;

namespace focal.Tests
{
    public class Method_id_315Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNegativeNumberThrowsArgumentException() { var exception = Assert.Throws<ArgumentException>(() => Method_id_315.IsKeithNumber(-1)); Assert.Contains("number cannot be negative", exception.Message); }
[Fact] internal void TestZeroReturnsTrue() { var result = Method_id_315.IsKeithNumber(0); Assert.True(result); }
[Fact] internal void TestSingleDigitNumberReturnsTrue() { var result = Method_id_315.IsKeithNumber(5); Assert.True(result); }
[Fact] internal void TestAnotherSingleDigitNumberReturnsTrue() { var result = Method_id_315.IsKeithNumber(9); Assert.True(result); }
[Fact] internal void TestKnownKeithNumber14ReturnsTrue() { var result = Method_id_315.IsKeithNumber(14); Assert.True(result); }
[Fact] internal void TestKnownKeithNumber19ReturnsTrue() { var result = Method_id_315.IsKeithNumber(19); Assert.True(result); }
[Fact] internal void TestKnownKeithNumber28ReturnsTrue() { var result = Method_id_315.IsKeithNumber(28); Assert.True(result); }
[Fact] internal void TestKnownKeithNumber47ReturnsTrue() { var result = Method_id_315.IsKeithNumber(47); Assert.True(result); }
[Fact] internal void TestKnownKeithNumber61ReturnsTrue() { var result = Method_id_315.IsKeithNumber(61); Assert.True(result); }
[Fact] internal void TestKnownKeithNumber75ReturnsTrue() { var result = Method_id_315.IsKeithNumber(75); Assert.True(result); }
[Fact] internal void TestNonKeithNumber10ReturnsFalse() { var result = Method_id_315.IsKeithNumber(10); Assert.False(result); }
[Fact] internal void TestNonKeithNumber15ReturnsFalse() { var result = Method_id_315.IsKeithNumber(15); Assert.False(result); }
[Fact] internal void TestNonKeithNumber20ReturnsFalse() { var result = Method_id_315.IsKeithNumber(20); Assert.False(result); }
[Fact] internal void TestNonKeithNumber100ReturnsFalse() { var result = Method_id_315.IsKeithNumber(100); Assert.False(result); }
[Fact] internal void TestLargeKeithNumber197ReturnsTrue() { var result = Method_id_315.IsKeithNumber(197); Assert.True(result); }
[Fact] internal void TestTwoDigitNonKeithNumber50ReturnsFalse() { var result = Method_id_315.IsKeithNumber(50); Assert.False(result); }
[Fact] internal void TestThreeDigitNonKeithNumber123ReturnsFalse() { var result = Method_id_315.IsKeithNumber(123); Assert.False(result); }

    }
}
