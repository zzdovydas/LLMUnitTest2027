using Xunit;

namespace focal.Tests
{
    public class Method_id_17Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullInputThrowsNullReferenceException() { var method = typeof(Method_id_17).GetMethod("BubbleSortMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var exception = Assert.Throws<System.Reflection.TargetInvocationException>(() => method!.Invoke(null, new object[] { null })); Assert.IsType<System.NullReferenceException>(exception.InnerException); }
[Fact] void TestEmptyArrayReturnsSameEmptyArray() { var input = new int[0]; var method = typeof(Method_id_17).GetMethod("BubbleSortMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[])method!.Invoke(null, new object[] { input }); Assert.Same(input, result); Assert.Empty(result); }
[Fact] void TestSingleElementReturnsSameArray() { var input = new[] { 42 }; var method = typeof(Method_id_17).GetMethod("BubbleSortMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[])method!.Invoke(null, new object[] { input }); Assert.Same(input, result); Assert.Equal(new[] { 42 }, result); }
[Fact] void TestSortedArrayRemainsUnchanged() { var input = new[] { -3, 0, 2, 7 }; var method = typeof(Method_id_17).GetMethod("BubbleSortMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[])method!.Invoke(null, new object[] { input }); Assert.Same(input, result); Assert.Equal(new[] { -3, 0, 2, 7 }, result); }
[Fact] void TestReverseSortedArrayIsSortedAscending() { var input = new[] { 4, 3, 2, 1 }; var method = typeof(Method_id_17).GetMethod("BubbleSortMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[])method!.Invoke(null, new object[] { input }); Assert.Same(input, result); Assert.Equal(new[] { 1, 2, 3, 4 }, result); }
[Fact] void TestDuplicateAndNegativeValuesAreSorted() { var input = new[] { 3, -1, 3, 0, -1 }; var method = typeof(Method_id_17).GetMethod("BubbleSortMax", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[])method!.Invoke(null, new object[] { input }); Assert.Same(input, result); Assert.Equal(new[] { -1, -1, 0, 3, 3 }, result); }

    }
}
