using Xunit;

namespace focal.Tests
{
    public class Method_id_439Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEqualNumbersReturnsSameNumber() { int a = 5; int b = 5; int result = Method_id_439.LCM(a, b); Assert.Equal(5, result); }
[Fact] public void TestFirstSmallerThanSecondReturnsLcm() { int a = 4; int b = 6; int result = Method_id_439.LCM(a, b); Assert.Equal(12, result); }
[Fact] public void TestFirstGreaterThanSecondReturnsLcm() { int a = 6; int b = 4; int result = Method_id_439.LCM(a, b); Assert.Equal(12, result); }
[Fact] public void TestCoprimeNumbersReturnsProduct() { int a = 3; int b = 7; int result = Method_id_439.LCM(a, b); Assert.Equal(21, result); }
[Fact] public void TestOneIsMultipleOfOther() { int a = 3; int b = 9; int result = Method_id_439.LCM(a, b); Assert.Equal(9, result); }
[Fact] public void TestOneAndNumberReturnsNumber() { int a = 1; int b = 8; int result = Method_id_439.LCM(a, b); Assert.Equal(8, result); }
[Theory] [InlineData(2, 3, 6)] [InlineData(10, 15, 30)] [InlineData(21, 6, 42)] [InlineData(1, 1, 1)] public void TestLcmTheoryReturnsExpected(int a, int b, int expected) { int result = Method_id_439.LCM(a, b); Assert.Equal(expected, result); }

    }
}
