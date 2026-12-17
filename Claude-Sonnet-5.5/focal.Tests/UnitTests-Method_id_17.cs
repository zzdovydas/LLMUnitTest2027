using Xunit;

namespace focal.Tests
{
    public class Method_id_17Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmpty() { var method = typeof(Method_id_17).GetMethod("BubbleSortMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = new int[0]; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { var method = typeof(Method_id_17).GetMethod("BubbleSortMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = new int[] { 5 }; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Equal(new int[] { 5 }, result); }
[Fact] public void TestAlreadySortedArrayRemainsSorted() { var method = typeof(Method_id_17).GetMethod("BubbleSortMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = new int[] { 1, 2, 3, 4, 5 }; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayIsSortedAscending() { var method = typeof(Method_id_17).GetMethod("BubbleSortMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = new int[] { 5, 4, 3, 2, 1 }; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { var method = typeof(Method_id_17).GetMethod("BubbleSortMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = new int[] { 3, 1, 2, 3, 1 }; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, result); }
[Fact] public void TestArrayWithNegativeNumbersIsSorted() { var method = typeof(Method_id_17).GetMethod("BubbleSortMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = new int[] { 0, -3, 7, -10, 4 }; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Equal(new int[] { -10, -3, 0, 4, 7 }, result); }
[Fact] public void TestSortingModifiesOriginalArrayAndReturnsSameReference() { var method = typeof(Method_id_17).GetMethod("BubbleSortMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = new int[] { 2, 1 }; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Same(input, result); Assert.Equal(new int[] { 1, 2 }, input); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var method = typeof(Method_id_17).GetMethod("BubbleSortMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(null, new object[] { null })); Assert.IsType<NullReferenceException>(ex.InnerException); }

    }
}
