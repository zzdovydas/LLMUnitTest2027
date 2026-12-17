using Xunit;

namespace focal.Tests
{
    public class Method_id_23Tests
    {
        // Generated tests will be inserted below.
        class MethodId23EmptyArrayTests { [Fact] void TestEmptyArrayReturnsSameArray() { var instance = new Method_id_23(); var input = new int[0]; var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Same(input, result); Assert.Empty(result); } }
class MethodId23SingleElementTests { [Fact] void TestSingleElementReturnsSameElement() { var instance = new Method_id_23(); var input = new[] { 7 }; var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Same(input, result); Assert.Equal(new[] { 7 }, result); } }
class MethodId23SortedArrayTests { [Fact] void TestSortedArrayRemainsUnchanged() { var instance = new Method_id_23(); var input = new[] { -3, 0, 4, 9 }; var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Same(input, result); Assert.Equal(new[] { -3, 0, 4, 9 }, result); } }
class MethodId23ReverseArrayTests { [Fact] void TestReverseArrayIsSortedAscending() { var instance = new Method_id_23(); var input = new[] { 5, 4, 3, 2, 1 }; var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Same(input, result); Assert.Equal(new[] { 1, 2, 3, 4, 5 }, result); } }
class MethodId23MixedValueTests { [Fact] void TestDuplicatesAndNegativeValuesAreSorted() { var instance = new Method_id_23(); var input = new[] { 0, -5, 3, -5, 2, 0, -1 }; var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var result = (int[])method.Invoke(instance, new object[] { input }); Assert.Same(input, result); Assert.Equal(new[] { -5, -5, -1, 0, 0, 2, 3 }, result); } }
class MethodId23NullInputTests { [Fact] void TestNullInputThrowsNullReferenceException() { var instance = new Method_id_23(); var method = typeof(Method_id_23).GetMethod("SelectionSort", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var exception = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(instance, new object[] { null })); Assert.IsType<NullReferenceException>(exception.InnerException); } }

    }
}
