using Xunit;

namespace focal.Tests
{
    public class Method_id_492Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPairsWithMatchingDifferenceReturnsCount() { var instance = new Method_id_492(); int[] array = new int[] { 1, 5, 3, 4, 2 }; int result = instance.GetNumberOfPairs(array, 2); Assert.Equal(3, result); }
[Fact] public void TestNoMatchingPairsReturnsZero() { var instance = new Method_id_492(); int[] array = new int[] { 1, 10, 20 }; int result = instance.GetNumberOfPairs(array, 3); Assert.Equal(0, result); }
[Fact] public void TestEmptyArrayReturnsZero() { var instance = new Method_id_492(); int[] array = new int[0]; int result = instance.GetNumberOfPairs(array, 1); Assert.Equal(0, result); }
[Fact] public void TestSingleElementArrayReturnsZero() { var instance = new Method_id_492(); int[] array = new int[] { 5 }; int result = instance.GetNumberOfPairs(array, 0); Assert.Equal(0, result); }
[Fact] public void TestZeroDifferenceWithDuplicatesCountsPairs() { var instance = new Method_id_492(); int[] array = new int[] { 2, 2, 2 }; int result = instance.GetNumberOfPairs(array, 0); Assert.Equal(3, result); }
[Fact] public void TestUnsortedArrayIsSortedAndCounted() { var instance = new Method_id_492(); int[] array = new int[] { 9, 1, 5, 3, 7 }; int result = instance.GetNumberOfPairs(array, 4); Assert.Equal(3, result); }
[Fact] public void TestNegativeNumbersReturnsCount() { var instance = new Method_id_492(); int[] array = new int[] { -3, -1, 1, 3 }; int result = instance.GetNumberOfPairs(array, 2); Assert.Equal(3, result); }
[Fact] public void TestNegativeDifferenceReturnsZero() { var instance = new Method_id_492(); int[] array = new int[] { 1, 2, 3 }; int result = instance.GetNumberOfPairs(array, -1); Assert.Equal(0, result); }
[Fact] public void TestNullArrayThrowsArgumentNullException() { var instance = new Method_id_492(); Assert.Throws<ArgumentNullException>(() => instance.GetNumberOfPairs(null, 1)); }

    }
}
