using Xunit;

namespace focal.Tests
{
    public class Method_id_492Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsZero() { var obj = new Method_id_492(); int[] array = new int[0]; int result = obj.GetNumberOfPairs(array, 5); Assert.Equal(0, result); }
[Fact] public void TestSingleElementArrayReturnsZero() { var obj = new Method_id_492(); int[] array = new int[] { 1 }; int result = obj.GetNumberOfPairs(array, 0); Assert.Equal(0, result); }
[Fact] public void TestPairsWithExactDifferenceReturnsCorrectCount() { var obj = new Method_id_492(); int[] array = new int[] { 1, 5, 3, 4, 2 }; int result = obj.GetNumberOfPairs(array, 2); Assert.Equal(3, result); }
[Fact] public void TestNoPairsMatchDifferenceReturnsZero() { var obj = new Method_id_492(); int[] array = new int[] { 1, 5, 9 }; int result = obj.GetNumberOfPairs(array, 2); Assert.Equal(0, result); }
[Fact] public void TestNegativeDifferenceReturnsZero() { var obj = new Method_id_492(); int[] array = new int[] { 1, 2, 3 }; int result = obj.GetNumberOfPairs(array, -1); Assert.Equal(0, result); }
[Fact] public void TestZeroDifferenceWithDuplicatesReturnsCorrectCount() { var obj = new Method_id_492(); int[] array = new int[] { 1, 1, 1, 2, 2 }; int result = obj.GetNumberOfPairs(array, 0); Assert.Equal(4, result); }
[Fact] public void TestNullArrayThrowsArgumentNullException() { var obj = new Method_id_492(); Assert.Throws<System.ArgumentNullException>(() => obj.GetNumberOfPairs(null, 1)); }

    }
}
