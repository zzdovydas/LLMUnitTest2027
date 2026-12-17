using Xunit;

namespace focal.Tests
{
    public class Method_id_506Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestTargetFoundAtBeginningReturnsZeroIndex() { int[] arr = new int[] { 5, 2, 8, 1 }; int target = 5; int expected = 0; int actual = Method_id_506.Search(arr, target); Assert.Equal(expected, actual); }
[Fact] public void TestTargetFoundInMiddleReturnsIndex() { int[] arr = new int[] { 5, 2, 8, 1 }; int target = 8; int expected = 2; int actual = Method_id_506.Search(arr, target); Assert.Equal(expected, actual); }
[Fact] public void TestTargetFoundAtEndReturnsIndex() { int[] arr = new int[] { 5, 2, 8, 1 }; int target = 1; int expected = 3; int actual = Method_id_506.Search(arr, target); Assert.Equal(expected, actual); }
[Fact] public void TestTargetNotFoundReturnsMinusOne() { int[] arr = new int[] { 5, 2, 8, 1 }; int target = 99; int expected = -1; int actual = Method_id_506.Search(arr, target); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyArrayReturnsMinusOne() { int[] arr = new int[0]; int target = 5; int expected = -1; int actual = Method_id_506.Search(arr, target); Assert.Equal(expected, actual); }
[Fact] public void TestMultipleOccurrencesReturnsFirstIndex() { int[] arr = new int[] { 5, 2, 8, 2, 1 }; int target = 2; int expected = 1; int actual = Method_id_506.Search(arr, target); Assert.Equal(expected, actual); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] arr = null; int target = 5; Assert.Throws<NullReferenceException>(() => Method_id_506.Search(arr, target)); }

    }
}
