using Xunit;

namespace focal.Tests
{
    public class Method_id_325Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBothZeroReturnsIntMaxValue() { var instance = new Method_id_325(); var result = instance.FindGcd(0, 0); Assert.Equal(int.MaxValue, result); }
[Fact] public void TestFirstZeroReturnsSecond() { var instance = new Method_id_325(); var result = instance.FindGcd(0, 5); Assert.Equal(5, result); }
[Fact] public void TestSecondZeroReturnsFirst() { var instance = new Method_id_325(); var result = instance.FindGcd(7, 0); Assert.Equal(7, result); }
[Fact] public void TestDivisibleNumbersReturnsSmaller() { var instance = new Method_id_325(); var result = instance.FindGcd(10, 5); Assert.Equal(5, result); }
[Fact] public void TestLoopExecutesMultipleIterations() { var instance = new Method_id_325(); var result = instance.FindGcd(48, 18); Assert.Equal(6, result); }
[Fact] public void TestCoprimeNumbersReturnsOne() { var instance = new Method_id_325(); var result = instance.FindGcd(17, 13); Assert.Equal(1, result); }
[Fact] public void TestFirstSmallerThanSecond() { var instance = new Method_id_325(); var result = instance.FindGcd(18, 48); Assert.Equal(6, result); }
[Fact] public void TestEqualNumbersReturnsSame() { var instance = new Method_id_325(); var result = instance.FindGcd(9, 9); Assert.Equal(9, result); }

    }
}
