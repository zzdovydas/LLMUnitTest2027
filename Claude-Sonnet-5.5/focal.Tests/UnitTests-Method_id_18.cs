using Xunit;

namespace focal.Tests
{
    public class Method_id_18Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmpty() { var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var input = new int[0]; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayReturnsSameElement() { var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var input = new int[] { 5 }; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Equal(new int[] { 5 }, result); }
[Fact] public void TestAscendingArrayIsSortedDescending() { var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var input = new int[] { 1, 2, 3, 4, 5 }; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Equal(new int[] { 5, 4, 3, 2, 1 }, result); }
[Fact] public void TestAlreadyDescendingArrayRemainsUnchanged() { var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var input = new int[] { 9, 7, 5, 3, 1 }; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Equal(new int[] { 9, 7, 5, 3, 1 }, result); }
[Fact] public void TestArrayWithDuplicatesIsSortedDescending() { var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var input = new int[] { 3, 1, 3, 2, 1 }; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Equal(new int[] { 3, 3, 2, 1, 1 }, result); }
[Fact] public void TestNegativeAndPositiveNumbersAreSortedDescending() { var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var input = new int[] { -3, 4, 0, -1, 2 }; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Equal(new int[] { 4, 2, 0, -1, -3 }, result); }
[Fact] public void TestAllEqualElementsRemainUnchanged() { var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var input = new int[] { 2, 2, 2 }; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Equal(new int[] { 2, 2, 2 }, result); }
[Fact] public void TestReturnsSameArrayInstanceSortedInPlace() { var method = typeof(Method_id_18).GetMethod("BubbleSortMin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var input = new int[] { 1, 3, 2 }; var result = (int[])method.Invoke(null, new object[] { input }); Assert.Same(input, result); Assert.Equal(new int[] { 3, 2, 1 }, input); }

    }
}
