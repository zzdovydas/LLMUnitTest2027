using Xunit;

namespace focal.Tests
{
    public class Method_id_38Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsSameArray() { var instance = new Method_id_38(); var method = typeof(Method_id_38).GetMethod("Sorter", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new int[0]; var actual = (int[])method.Invoke(instance, new object[] { input }); Assert.Same(input, actual); Assert.Empty(actual); }
[Fact] public void TestSingleElementReturnsSameArray() { var instance = new Method_id_38(); var method = typeof(Method_id_38).GetMethod("Sorter", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new[] { 42 }; var actual = (int[])method.Invoke(instance, new object[] { input }); Assert.Same(input, actual); Assert.Equal(new[] { 42 }, actual); }
[Fact] public void TestUnsortedArrayReturnsSortedArray() { var instance = new Method_id_38(); var method = typeof(Method_id_38).GetMethod("Sorter", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new[] { 3, 1, 2 }; var actual = (int[])method.Invoke(instance, new object[] { input }); Assert.Equal(new[] { 1, 2, 3 }, actual); }
[Fact] public void TestTenElementArrayWritesProgressPercentages() { var instance = new Method_id_38(); var method = typeof(Method_id_38).GetMethod("Sorter", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var input = new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }; var originalOutput = System.Console.Out; var writer = new System.IO.StringWriter(System.Globalization.CultureInfo.InvariantCulture); System.Console.SetOut(writer); int[] actual; try { actual = (int[])method.Invoke(instance, new object[] { input }); } finally { System.Console.SetOut(originalOutput); } Assert.Equal(input, actual); Assert.Equal("10% 20% 30% 40% 50% 60% 70% 80% ", writer.ToString()); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var instance = new Method_id_38(); var method = typeof(Method_id_38).GetMethod("Sorter", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); var exception = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(instance, new object[] { null })); Assert.IsType<System.NullReferenceException>(exception.InnerException); }

    }
}
