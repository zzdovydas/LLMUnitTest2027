using Xunit;

namespace focal.Tests
{
    public class Method_id_18Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyArrayReturnsEmpty() { var input = new int[0]; var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[])method.Invoke(null, new object[] { input }); Xunit.Assert.Same(input, result); Xunit.Assert.Empty(result); }
[Fact] void TestSingleElementReturnsSameElement() { var input = new[] { 7 }; var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[])method.Invoke(null, new object[] { input }); Xunit.Assert.Same(input, result); Xunit.Assert.Equal(new[] { 7 }, result); }
[Fact] void TestDescendingArrayRemainsDescending() { var input = new[] { 5, 4, 3, 2, 1 }; var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[])method.Invoke(null, new object[] { input }); Xunit.Assert.Same(input, result); Xunit.Assert.Equal(new[] { 5, 4, 3, 2, 1 }, result); }
[Fact] void TestAscendingArrayIsSortedDescending() { var input = new[] { 1, 2, 3, 4 }; var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[])method.Invoke(null, new object[] { input }); Xunit.Assert.Same(input, result); Xunit.Assert.Equal(new[] { 4, 3, 2, 1 }, result); }
[Fact] void TestEqualElementsRemainUnchanged() { var input = new[] { 4, 4, 4 }; var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[])method.Invoke(null, new object[] { input }); Xunit.Assert.Same(input, result); Xunit.Assert.Equal(new[] { 4, 4, 4 }, result); }
[Fact] void TestMixedValuesWithDuplicatesAndNegativesAreSortedDescending() { var input = new[] { 3, -1, 3, 2, -5, 0 }; var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var result = (int[])method.Invoke(null, new object[] { input }); Xunit.Assert.Same(input, result); Xunit.Assert.Equal(new[] { 3, 3, 2, 0, -1, -5 }, result); }
[Fact] void TestNullInputThrowsNullReferenceException() { var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var exception = Xunit.Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(null, new object[] { null })); Xunit.Assert.IsType<System.NullReferenceException>(exception.InnerException); }

    }
}
