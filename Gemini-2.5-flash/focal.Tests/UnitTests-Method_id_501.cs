using Xunit;

namespace focal.Tests
{
    public class Method_id_501Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void AddZeroReturnsOne() { Method_id_501 instance = new Method_id_501(); int result = instance.Add(0); Assert.Equal(1, result); }
[Fact] public void AddOneReturnsTwo() { Method_id_501 instance = new Method_id_501(); int result = instance.Add(1); Assert.Equal(2, result); }
[Fact] public void AddTwoReturnsThree() { Method_id_501 instance = new Method_id_501(); int result = instance.Add(2); Assert.Equal(3, result); }
[Fact] public void AddThreeReturnsFour() { Method_id_501 instance = new Method_id_501(); int result = instance.Add(3); Assert.Equal(4, result); }
[Fact] public void AddIntMaxValueReturnsIntMinValue() { Method_id_501 instance = new Method_id_501(); int result = instance.Add(int.MaxValue); Assert.Equal(int.MinValue, result); }
[Fact] public void AddNegativeOneReturnsZero() { Method_id_501 instance = new Method_id_501(); int result = instance.Add(-1); Assert.Equal(0, result); }
[Fact] public void AddIntMinValueReturnsIntMinValuePlusOne() { Method_id_501 instance = new Method_id_501(); int result = instance.Add(int.MinValue); Assert.Equal(int.MinValue + 1, result); }

    }
}
