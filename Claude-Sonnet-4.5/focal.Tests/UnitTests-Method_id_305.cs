using Xunit;

namespace focal.Tests
{
    public class Method_id_305Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestGenerateFibWithZeroReturnsOne() { var instance = new Method_id_305(); var result = instance.GenerateFib(0); Assert.Equal(1, result); }
[Fact] internal void TestGenerateFibWithOneReturnsOne() { var instance = new Method_id_305(); var result = instance.GenerateFib(1); Assert.Equal(1, result); }
[Fact] internal void TestGenerateFibWithTwoReturnsTwo() { var instance = new Method_id_305(); var result = instance.GenerateFib(2); Assert.Equal(2, result); }
[Fact] internal void TestGenerateFibWithThreeReturnsThree() { var instance = new Method_id_305(); var result = instance.GenerateFib(3); Assert.Equal(3, result); }
[Fact] internal void TestGenerateFibWithFourReturnsFive() { var instance = new Method_id_305(); var result = instance.GenerateFib(4); Assert.Equal(5, result); }
[Fact] internal void TestGenerateFibWithFiveReturnsEight() { var instance = new Method_id_305(); var result = instance.GenerateFib(5); Assert.Equal(8, result); }
[Fact] internal void TestGenerateFibWithSixReturnsThirteen() { var instance = new Method_id_305(); var result = instance.GenerateFib(6); Assert.Equal(13, result); }
[Fact] internal void TestGenerateFibWithTenReturnsFiftyNine() { var instance = new Method_id_305(); var result = instance.GenerateFib(10); Assert.Equal(89, result); }

    }
}
