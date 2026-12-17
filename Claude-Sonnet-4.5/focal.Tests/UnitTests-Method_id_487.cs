using Xunit;

namespace focal.Tests
{
    public class Method_id_487Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsTrue() { var instance = new Method_id_487(); int[] array = new int[0]; bool result = instance.CheckAligned(array); Assert.True(result); }
[Fact] internal void TestSingleElementArrayReturnsTrue() { var instance = new Method_id_487(); int[] array = new int[] { 5 }; bool result = instance.CheckAligned(array); Assert.True(result); }
[Fact] internal void TestTwoElementsAscendingReturnsTrue() { var instance = new Method_id_487(); int[] array = new int[] { 1, 2 }; bool result = instance.CheckAligned(array); Assert.True(result); }
[Fact] internal void TestTwoElementsEqualReturnsTrue() { var instance = new Method_id_487(); int[] array = new int[] { 5, 5 }; bool result = instance.CheckAligned(array); Assert.True(result); }
[Fact] internal void TestTwoElementsDescendingReturnsFalse() { var instance = new Method_id_487(); int[] array = new int[] { 5, 3 }; bool result = instance.CheckAligned(array); Assert.False(result); }
[Fact] internal void TestMultipleElementsAllAscendingReturnsTrue() { var instance = new Method_id_487(); int[] array = new int[] { 1, 2, 3, 4, 5 }; bool result = instance.CheckAligned(array); Assert.True(result); }
[Fact] internal void TestMultipleElementsWithEqualValuesReturnsTrue() { var instance = new Method_id_487(); int[] array = new int[] { 1, 2, 2, 3, 3, 4 }; bool result = instance.CheckAligned(array); Assert.True(result); }
[Fact] internal void TestMultipleElementsWithDescendingReturnsFalse() { var instance = new Method_id_487(); int[] array = new int[] { 1, 2, 3, 2, 4 }; bool result = instance.CheckAligned(array); Assert.False(result); }
[Fact] internal void TestMultipleElementsDescendingAtStartReturnsFalse() { var instance = new Method_id_487(); int[] array = new int[] { 5, 4, 3, 2, 1 }; bool result = instance.CheckAligned(array); Assert.False(result); }
[Fact] internal void TestMultipleElementsDescendingAtEndReturnsFalse() { var instance = new Method_id_487(); int[] array = new int[] { 1, 2, 3, 4, 3 }; bool result = instance.CheckAligned(array); Assert.False(result); }
[Fact] internal void TestNegativeNumbersAscendingReturnsTrue() { var instance = new Method_id_487(); int[] array = new int[] { -5, -3, -1, 0, 2 }; bool result = instance.CheckAligned(array); Assert.True(result); }
[Fact] internal void TestNegativeNumbersDescendingReturnsFalse() { var instance = new Method_id_487(); int[] array = new int[] { -1, -3, -5 }; bool result = instance.CheckAligned(array); Assert.False(result); }

    }
}
