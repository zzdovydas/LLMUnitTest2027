using Xunit;

namespace focal.Tests
{
    public class Method_id_22Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyArrayReturnsEmptyArray() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = System.Array.Empty<int>(); var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Empty(result); Assert.Same(input, result); }
[Fact] void TestSingleElementArrayRemainsUnchanged() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new[] { 42 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new[] { 42 }, result); Assert.Same(input, result); }
[Fact] void TestAlreadySortedArrayRemainsSorted() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new[] { 1, 2, 3, 4, 5 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new[] { 1, 2, 3, 4, 5 }, result); Assert.Same(input, result); }
[Fact] void TestUnsortedArrayIsSorted() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new[] { 4, 1, 3, 2 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new[] { 1, 2, 3, 4 }, result); Assert.Same(input, result); }
[Fact] void TestArrayWithDuplicatesAndNegativeValuesIsSorted() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new[] { 3, -1, 3, 0, -1 }; var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new[] { -1, -1, 0, 3, 3 }, result); Assert.Same(input, result); }
[Fact] void TestNullArrayThrowsNullReferenceException() { var instance = new Method_id_22(); var method = typeof(Method_id_22).GetMethod("BubbleSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var exception = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(instance, new object[] { null })); Assert.IsType<NullReferenceException>(exception.InnerException); }

    }
}
