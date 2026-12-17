using Xunit;

namespace focal.Tests
{
    public class Method_id_382Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsIntMinValue() { var instance = new Method_id_382(); var result = instance.FindMax(new int[0]); Assert.Equal(int.MinValue, result); }
[Fact] public void TestSingleElementReturnsThatElement() { var instance = new Method_id_382(); var result = instance.FindMax(new int[] { 5 }); Assert.Equal(5, result); }
[Fact] public void TestMultiplePositiveNumbersReturnsMax() { var instance = new Method_id_382(); var result = instance.FindMax(new int[] { 1, 7, 3, 9, 2 }); Assert.Equal(9, result); }
[Fact] public void TestNegativeNumbersReturnsLargestNegative() { var instance = new Method_id_382(); var result = instance.FindMax(new int[] { -5, -2, -9 }); Assert.Equal(-2, result); }
[Fact] public void TestArrayWithIntMinValueReturnsIntMinValue() { var instance = new Method_id_382(); var result = instance.FindMax(new int[] { int.MinValue, int.MinValue }); Assert.Equal(int.MinValue, result); }
[Fact] public void TestMixedNumbersReturnsMax() { var instance = new Method_id_382(); var result = instance.FindMax(new int[] { -1, 0, 4, -8 }); Assert.Equal(4, result); }
[Fact] public void TestNullArrayThrowsArgumentNullException() { var instance = new Method_id_382(); Assert.Throws<ArgumentNullException>(() => instance.FindMax(null)); }

    }
}
