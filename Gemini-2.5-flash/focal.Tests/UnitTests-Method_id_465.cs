using Xunit;

namespace focal.Tests
{
    public class Method_id_465Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindEmptyArrayReturnsMinusOne() { var array = new int[] {}; var target = 5; var expected = -1; var actual = Method_id_465.Find(array, target); Assert.Equal(expected, actual); }
[Fact] public void FindTargetAtBeginningReturnsCorrectIndex() { var array = new int[] {10, 20, 30, 40, 50}; var target = 10; var expected = 0; var actual = Method_id_465.Find(array, target); Assert.Equal(expected, actual); }
[Fact] public void FindTargetAtEndReturnsCorrectIndex() { var array = new int[] {10, 20, 30, 40, 50}; var target = 50; var expected = 4; var actual = Method_id_465.Find(array, target); Assert.Equal(expected, actual); }
[Fact] public void FindTargetInMiddleOddLengthArrayReturnsCorrectIndex() { var array = new int[] {10, 20, 30, 40, 50}; var target = 30; var expected = 2; var actual = Method_id_465.Find(array, target); Assert.Equal(expected, actual); }
[Fact] public void FindTargetInMiddleEvenLengthArrayReturnsCorrectIndex() { var array = new int[] {10, 20, 30, 40, 50, 60}; var target = 40; var expected = 3; var actual = Method_id_465.Find(array, target); Assert.Equal(expected, actual); }
[Fact] public void FindTargetNotPresentSmallerThanAllReturnsMinusOne() { var array = new int[] {10, 20, 30}; var target = 5; var expected = -1; var actual = Method_id_465.Find(array, target); Assert.Equal(expected, actual); }
[Fact] public void FindTargetNotPresentLargerThanAllReturnsMinusOne() { var array = new int[] {10, 20, 30}; var target = 35; var expected = -1; var actual = Method_id_465.Find(array, target); Assert.Equal(expected, actual); }
[Fact] public void FindTargetNotPresentInMiddleReturnsMinusOne() { var array = new int[] {10, 20, 30, 40, 50}; var target = 25; var expected = -1; var actual = Method_id_465.Find(array, target); Assert.Equal(expected, actual); }
[Fact] public void FindTargetInSingleElementArrayReturnsZero() { var array = new int[] {100}; var target = 100; var expected = 0; var actual = Method_id_465.Find(array, target); Assert.Equal(expected, actual); }
[Fact] public void FindTargetNotInSingleElementArrayReturnsMinusOne() { var array = new int[] {100}; var target = 50; var expected = -1; var actual = Method_id_465.Find(array, target); Assert.Equal(expected, actual); }

    }
}
