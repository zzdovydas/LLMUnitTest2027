using Xunit;

namespace focal.Tests
{
    public class Method_id_501Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAddZeroReturnsOne() { var obj = new Method_id_501(); int result = obj.Add(0); Assert.Equal(1, result); }
[Fact] public void TestAddOneReturnsTwo() { var obj = new Method_id_501(); int result = obj.Add(1); Assert.Equal(2, result); }
[Fact] public void TestAddTwoReturnsThree() { var obj = new Method_id_501(); int result = obj.Add(2); Assert.Equal(3, result); }
[Fact] public void TestAddMaxIntReturnsZero() { var obj = new Method_id_501(); int result = obj.Add(int.MaxValue); Assert.Equal(0, result); }
[Fact] public void TestAddNegativeOneReturnsZero() { var obj = new Method_id_501(); int result = obj.Add(-1); Assert.Equal(0, result); }
[Fact] public void TestAddNegativeTwoReturnsMinusOne() { var obj = new Method_id_501(); int result = obj.Add(-2); Assert.Equal(-1, result); }
[Fact] public void TestAddWithMultipleTrailingOnes() { var obj = new Method_id_501(); int input = 7; int result = obj.Add(input); Assert.Equal(8, result); }
[Fact] public void TestAddWithRightmostZeroAtFourthBit() { var obj = new Method_id_501(); int input = 11; int result = obj.Add(input); Assert.Equal(12, result); }

    }
}
