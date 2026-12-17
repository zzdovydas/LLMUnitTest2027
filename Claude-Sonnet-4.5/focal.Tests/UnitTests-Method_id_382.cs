using Xunit;

namespace focal.Tests
{
    public class Method_id_382Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsMinValue() { var instance = new Method_id_382(); int[] palindromeLengths = new int[0]; int result = instance.FindMax(palindromeLengths); Assert.Equal(int.MinValue, result); }
[Fact] internal void TestSingleElementArray() { var instance = new Method_id_382(); int[] palindromeLengths = new int[] { 5 }; int result = instance.FindMax(palindromeLengths); Assert.Equal(5, result); }
[Fact] internal void TestMultipleElementsReturnsMaximum() { var instance = new Method_id_382(); int[] palindromeLengths = new int[] { 3, 7, 2, 9, 1 }; int result = instance.FindMax(palindromeLengths); Assert.Equal(9, result); }
[Fact] internal void TestAllNegativeValues() { var instance = new Method_id_382(); int[] palindromeLengths = new int[] { -5, -10, -3, -7 }; int result = instance.FindMax(palindromeLengths); Assert.Equal(-3, result); }
[Fact] internal void TestMixedPositiveAndNegativeValues() { var instance = new Method_id_382(); int[] palindromeLengths = new int[] { -5, 10, -3, 7 }; int result = instance.FindMax(palindromeLengths); Assert.Equal(10, result); }
[Fact] internal void TestArrayWithMaxIntValue() { var instance = new Method_id_382(); int[] palindromeLengths = new int[] { 100, int.MaxValue, 50 }; int result = instance.FindMax(palindromeLengths); Assert.Equal(int.MaxValue, result); }
[Fact] internal void TestArrayWithMinIntValue() { var instance = new Method_id_382(); int[] palindromeLengths = new int[] { int.MinValue, 10, 5 }; int result = instance.FindMax(palindromeLengths); Assert.Equal(10, result); }
[Fact] internal void TestArrayWithAllSameValues() { var instance = new Method_id_382(); int[] palindromeLengths = new int[] { 5, 5, 5, 5 }; int result = instance.FindMax(palindromeLengths); Assert.Equal(5, result); }
[Fact] internal void TestArrayWithZeros() { var instance = new Method_id_382(); int[] palindromeLengths = new int[] { 0, 0, 0 }; int result = instance.FindMax(palindromeLengths); Assert.Equal(0, result); }

    }
}
