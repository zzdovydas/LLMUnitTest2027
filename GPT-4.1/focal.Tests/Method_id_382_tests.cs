using Xunit;

namespace focal.Tests
{
    public class Method_id_382Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindMaxWithNullInputThrowsArgumentNullException() { var instance = new Method_id_382(); Assert.Throws<ArgumentNullException>(() => instance.FindMax(null)); }
[Fact] public void FindMaxWithEmptyArrayReturnsIntMinValue() { var instance = new Method_id_382(); int[] input = new int[0]; var result = instance.FindMax(input); Assert.Equal(int.MinValue, result); }
[Fact] public void FindMaxWithMultipleElementsReturnsMaxValue() { var instance = new Method_id_382(); int[] input = new int[] { 2, 7, 4, 1 }; var result = instance.FindMax(input); Assert.Equal(7, result); }
[Fact] public void FindMaxWithAllNegativeNumbersReturnsMaxValue() { var instance = new Method_id_382(); int[] input = new int[] { -20, -4, -5 }; var result = instance.FindMax(input); Assert.Equal(-4, result); }
[Fact] public void FindMaxWithIntMinValueInInputReturnsCorrectMax() { var instance = new Method_id_382(); int[] input = new int[] { int.MinValue, -1000, -50 }; var result = instance.FindMax(input); Assert.Equal(-50, result); }

    }
}
