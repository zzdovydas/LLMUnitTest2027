using Xunit;

namespace focal.Tests
{
    public class Method_id_466Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindEmptyArrayReturnsNegativeOne() { int[] array = new int[0]; int target = 5; int result = Method_id_466.Find(array, target); Assert.Equal(-1, result); }
[Fact] public void FindTargetAtBeginningReturnsCorrectIndex() { int[] array = {10, 20, 30}; int target = 10; int result = Method_id_466.Find(array, target); Assert.Equal(0, result); }
[Fact] public void FindTargetInMiddleReturnsCorrectIndex() { int[] array = {10, 20, 30}; int target = 20; int result = Method_id_466.Find(array, target); Assert.Equal(1, result); }
[Fact] public void FindTargetAtEndReturnsCorrectIndex() { int[] array = {10, 20, 30}; int target = 30; int result = Method_id_466.Find(array, target); Assert.Equal(2, result); }
[Fact] public void FindTargetNotFoundReturnsNegativeOne() { int[] array = {10, 20, 30}; int target = 5; int result = Method_id_466.Find(array, target); Assert.Equal(-1, result); }
[Fact] public void FindSingleElementArrayTargetFoundReturnsZero() { int[] array = {50}; int target = 50; int result = Method_id_466.Find(array, target); Assert.Equal(0, result); }
[Fact] public void FindSingleElementArrayTargetNotFoundReturnsNegativeOne() { int[] array = {50}; int target = 10; int result = Method_id_466.Find(array, target); Assert.Equal(-1, result); }
[Fact] public void FindArrayWithDuplicatesReturnsFirstOccurrenceIndex() { int[] array = {10, 20, 10, 30}; int target = 10; int result = Method_id_466.Find(array, target); Assert.Equal(0, result); }

    }
}
