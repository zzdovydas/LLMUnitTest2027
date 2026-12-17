using Xunit;

namespace focal.Tests
{
    public class Method_id_38Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSorterWithUnsortedArrayReturnsSorted() { var instance = new Method_id_38(); var method = typeof(Method_id_38).GetMethod("Sorter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); var input = new int[] { 5, 3, 8, 1, 2 }; var expected = new int[] { 1, 2, 3, 5, 8 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(expected, result); }
[Fact] public void TestSorterWithAlreadySortedArrayReturnsSorted() { var instance = new Method_id_38(); var method = typeof(Method_id_38).GetMethod("Sorter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); var input = new int[] { 1, 2, 3, 4, 5 }; var expected = new int[] { 1, 2, 3, 4, 5 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(expected, result); }
[Fact] public void TestSorterWithEmptyArrayReturnsEmpty() { var instance = new Method_id_38(); var method = typeof(Method_id_38).GetMethod("Sorter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); var input = new int[0]; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Empty(result); }
[Fact] public void TestSorterWithSingleElementReturnsSameElement() { var instance = new Method_id_38(); var method = typeof(Method_id_38).GetMethod("Sorter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); var input = new int[] { 42 }; var expected = new int[] { 42 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(expected, result); }
[Fact] public void TestSorterWithTenElementsHitsPercentageBranch() { var instance = new Method_id_38(); var method = typeof(Method_id_38).GetMethod("Sorter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); var input = new int[] { 10, 9, 8, 7, 6, 5, 4, 3, 2, 1 }; var expected = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(expected, result); }
[Fact] public void TestSorterWithDuplicatesReturnsSorted() { var instance = new Method_id_38(); var method = typeof(Method_id_38).GetMethod("Sorter", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); var input = new int[] { 3, 1, 2, 3, 1 }; var expected = new int[] { 1, 1, 2, 3, 3 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(expected, result); }

    }
}
