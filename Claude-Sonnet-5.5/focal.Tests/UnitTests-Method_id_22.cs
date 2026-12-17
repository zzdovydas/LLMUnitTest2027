using Xunit;

namespace focal.Tests
{
    public class Method_id_22Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUnsortedArrayIsSorted() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new int[] { 5, 2, 9, 1, 3 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new int[] { 1, 2, 3, 5, 9 }, result); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new int[] { 1, 2, 3, 4, 5 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestReverseSortedArrayIsSorted() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new int[] { 5, 4, 3, 2, 1 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, result); }
[Fact] public void TestArrayWithDuplicatesIsSorted() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new int[] { 3, 1, 3, 2, 1 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new int[] { 1, 1, 2, 3, 3 }, result); }
[Fact] public void TestEmptyArrayReturnsEmptyArray() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new int[0]; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSameArray() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new int[] { 7 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new int[] { 7 }, result); }
[Fact] public void TestNegativeNumbersAreSorted() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new int[] { 0, -5, 3, -1, -10 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new int[] { -10, -5, -1, 0, 3 }, result); }
[Fact] public void TestSortsInPlaceAndReturnsSameReference() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new int[] { 2, 1 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Same(input, result); Assert.Equal(new int[] { 1, 2 }, input); }
[Fact] public void TestNullInputThrowsException() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(instance, new object[] { null })); Assert.IsType<NullReferenceException>(ex.InnerException); }

    }
}
