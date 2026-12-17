using Xunit;

namespace focal.Tests
{
    public class Method_id_305Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(0, 1)] [InlineData(1, 1)] public void GenerateFibReturnsOneForBaseCases(int input, int expected) { var instance = new Method_id_305(); var result = instance.GenerateFib(input); Assert.Equal(expected, result); }
[Fact] public void GenerateFibReturnsCorrectValueForInputTwo() { var instance = new Method_id_305(); var result = instance.GenerateFib(2); Assert.Equal(2, result); }
[Fact] public void GenerateFibReturnsCorrectValueForInputThree() { var instance = new Method_id_305(); var result = instance.GenerateFib(3); Assert.Equal(3, result); }
[Fact] public void GenerateFibReturnsCorrectValueForInputFive() { var instance = new Method_id_305(); var result = instance.GenerateFib(5); Assert.Equal(8, result); }

    }
}
