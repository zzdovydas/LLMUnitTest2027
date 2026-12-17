using Xunit;

namespace focal.Tests
{
    public class Method_id_305Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGenerateFibWithZeroReturnsOne() { var obj = new Method_id_305(); int result = obj.GenerateFib(0); Assert.Equal(1, result); }
[Fact] public void TestGenerateFibWithOneReturnsOne() { var obj = new Method_id_305(); int result = obj.GenerateFib(1); Assert.Equal(1, result); }
[Fact] public void TestGenerateFibWithTwoReturnsTwo() { var obj = new Method_id_305(); int result = obj.GenerateFib(2); Assert.Equal(2, result); }
[Fact] public void TestGenerateFibWithFiveReturnsEight() { var obj = new Method_id_305(); int result = obj.GenerateFib(5); Assert.Equal(8, result); }

    }
}
