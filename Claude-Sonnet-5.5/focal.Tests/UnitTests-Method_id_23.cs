using Xunit;

namespace focal.Tests
{
    public class Method_id_23Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUnsortedArrayReturnsSortedArray() { var instance = new Method_id_23(); var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); int[] input = new int[] { 5, 3, 8, 1, 2 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new int[] { 1, 2, 3, 5, 8 }, result); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { var instance = new Method_id_23(); var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); int[] input = new int[] { 1, 2, 3, 4, 5 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayReturnsSortedArray() { var instance = new Method_id_23(); var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); int[] input = new int[] { 9, 7, 5, 3, 1 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new int[] { 1, 3, 5, 7, 9 }, result); }
[Fact] public void TestEmptyArrayReturnsEmptyArray() { var instance = new Method_id_23(); var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); int[] input = new int[0]; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { var instance = new Method_id_23(); var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); int[] input = new int[] { 42 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new int[] { 42 }, result); }
[Fact] public void TestArrayWithDuplicatesReturnsSortedArray() { var instance = new Method_id_23(); var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); int[] input = new int[] { 4, 2, 4, 1, 2 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new int[] { 1, 2, 2, 4, 4 }, result); }
[Fact] public void TestArrayWithNegativeNumbersReturnsSortedArray() { var instance = new Method_id_23(); var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); int[] input = new int[] { 3, -1, 0, -5, 2 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new int[] { -5, -1, 0, 2, 3 }, result); }
[Fact] public void TestSortModifiesOriginalArrayAndReturnsSameReference() { var instance = new Method_id_23(); var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); int[] input = new int[] { 2, 1 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Same(input, result); Assert.Equal(new int[] { 1, 2 }, input); }
[Fact] public void TestNullArrayThrowsException() { var instance = new Method_id_23(); var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(instance, new object[] { null })); Assert.IsType<NullReferenceException>(ex.InnerException); }

    }
}
