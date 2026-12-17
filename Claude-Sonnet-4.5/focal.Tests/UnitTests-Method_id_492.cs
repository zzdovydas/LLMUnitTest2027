using Xunit;

namespace focal.Tests
{
    public class Method_id_492Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNullArrayThrowsArgumentNullException() { var instance = new Method_id_492(); Assert.Throws<ArgumentNullException>(() => instance.GetNumberOfPairs(null, 1)); }
[Fact] internal void TestEmptyArrayReturnsZero() { var instance = new Method_id_492(); int result = instance.GetNumberOfPairs(new int[0], 1); Assert.Equal(0, result); }
[Fact] internal void TestSingleElementArrayReturnsZero() { var instance = new Method_id_492(); int result = instance.GetNumberOfPairs(new int[] { 5 }, 1); Assert.Equal(0, result); }
[Fact] internal void TestNoPairsWithGivenDifference() { var instance = new Method_id_492(); int result = instance.GetNumberOfPairs(new int[] { 1, 2, 3, 4 }, 10); Assert.Equal(0, result); }
[Fact] internal void TestOnePairWithDifferenceOne() { var instance = new Method_id_492(); int result = instance.GetNumberOfPairs(new int[] { 1, 2 }, 1); Assert.Equal(1, result); }
[Fact] internal void TestMultiplePairsWithSameDifference() { var instance = new Method_id_492(); int result = instance.GetNumberOfPairs(new int[] { 1, 2, 3, 4 }, 1); Assert.Equal(3, result); }
[Fact] internal void TestMultiplePairsWithDifferenceTwo() { var instance = new Method_id_492(); int result = instance.GetNumberOfPairs(new int[] { 1, 3, 5, 7 }, 2); Assert.Equal(3, result); }
[Fact] internal void TestUnsortedArrayGetsSorted() { var instance = new Method_id_492(); int result = instance.GetNumberOfPairs(new int[] { 5, 3, 1, 4, 2 }, 1); Assert.Equal(4, result); }
[Fact] internal void TestDuplicateElements() { var instance = new Method_id_492(); int result = instance.GetNumberOfPairs(new int[] { 1, 1, 2, 2 }, 1); Assert.Equal(2, result); }
[Fact] internal void TestAllSameElements() { var instance = new Method_id_492(); int result = instance.GetNumberOfPairs(new int[] { 5, 5, 5, 5 }, 0); Assert.Equal(6, result); }
[Fact] internal void TestDifferenceZero() { var instance = new Method_id_492(); int result = instance.GetNumberOfPairs(new int[] { 1, 2, 3 }, 0); Assert.Equal(0, result); }
[Fact] internal void TestNegativeNumbers() { var instance = new Method_id_492(); int result = instance.GetNumberOfPairs(new int[] { -5, -3, -1, 1 }, 2); Assert.Equal(3, result); }
[Fact] internal void TestBreakConditionWhenDifferenceExceeds() { var instance = new Method_id_492(); int result = instance.GetNumberOfPairs(new int[] { 1, 2, 10, 11 }, 1); Assert.Equal(2, result); }
[Fact] internal void TestLargeArray() { var instance = new Method_id_492(); int[] array = new int[] { 1, 5, 3, 4, 2, 10, 8, 6, 9, 7 }; int result = instance.GetNumberOfPairs(array, 1); Assert.Equal(9, result); }
[Fact] internal void TestNegativeDifference() { var instance = new Method_id_492(); int result = instance.GetNumberOfPairs(new int[] { 1, 2, 3, 4 }, -1); Assert.Equal(0, result); }

    }
}
