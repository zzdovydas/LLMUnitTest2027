using Xunit;

namespace focal.Tests
{
    public class Method_id_506Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SearchTargetFoundInMiddle() { int[] arr = { 1, 2, 3, 4, 5 }; int target = 3; int expectedIndex = 2; int actualIndex = Method_id_506.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void SearchTargetFoundAtBeginning() { int[] arr = { 10, 20, 30 }; int target = 10; int expectedIndex = 0; int actualIndex = Method_id_506.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void SearchTargetFoundAtEnd() { int[] arr = { 5, 10, 15, 20 }; int target = 20; int expectedIndex = 3; int actualIndex = Method_id_506.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void SearchTargetNotFound() { int[] arr = { 1, 2, 3, 4, 5 }; int target = 99; int expectedIndex = -1; int actualIndex = Method_id_506.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void SearchEmptyArray() { int[] arr = new int[0]; int target = 5; int expectedIndex = -1; int actualIndex = Method_id_506.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void SearchSingleElementArrayTargetFound() { int[] arr = { 7 }; int target = 7; int expectedIndex = 0; int actualIndex = Method_id_506.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void SearchSingleElementArrayTargetNotFound() { int[] arr = { 7 }; int target = 8; int expectedIndex = -1; int actualIndex = Method_id_506.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void SearchDuplicateElementsTargetFirstOccurrence() { int[] arr = { 1, 5, 2, 5, 3 }; int target = 5; int expectedIndex = 1; int actualIndex = Method_id_506.Search(arr, target); Assert.Equal(expectedIndex, actualIndex); }
[Fact] public void SearchNullArrayThrowsNullReferenceException() { int[] arr = null; int target = 1; Assert.Throws<NullReferenceException>(() => Method_id_506.Search(arr, target)); }

    }
}
