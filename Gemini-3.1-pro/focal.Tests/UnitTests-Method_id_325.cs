using Xunit;

namespace focal.Tests
{
    public class Method_id_325Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindGcdBothZeroReturnsMaxValue() { var obj = new Method_id_325(); var result = obj.FindGcd(0, 0); Assert.Equal(int.MaxValue, result); }
[Fact] public void FindGcdFirstZeroReturnsSecond() { var obj = new Method_id_325(); var result = obj.FindGcd(0, 5); Assert.Equal(5, result); }
[Fact] public void FindGcdSecondZeroReturnsFirst() { var obj = new Method_id_325(); var result = obj.FindGcd(7, 0); Assert.Equal(7, result); }
[Fact] public void FindGcdPositiveNumbersReturnsGcd() { var obj = new Method_id_325(); var result = obj.FindGcd(54, 24); Assert.Equal(6, result); }
[Fact] public void FindGcdCoprimeNumbersReturnsOne() { var obj = new Method_id_325(); var result = obj.FindGcd(17, 13); Assert.Equal(1, result); }
[Fact] public void FindGcdMultipleReturnsSmaller() { var obj = new Method_id_325(); var result = obj.FindGcd(10, 5); Assert.Equal(5, result); }

    }
}
