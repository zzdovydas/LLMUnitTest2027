using Xunit;

namespace focal.Tests
{
    public class Method_id_464Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestShuffleNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_464.Shuffle(null)); }
[Fact] public void TestShuffleEmptyArrayRemainsEmpty() { int[] array = new int[0]; Method_id_464.Shuffle(array); Assert.Empty(array); }
[Fact] public void TestShuffleSingleElementArrayRemainsUnchanged() { int[] array = new int[] { 42 }; Method_id_464.Shuffle(array); Assert.Single(array); Assert.Equal(42, array[0]); }
[Fact] public void TestShuffleTwoElementsAlwaysSwaps() { int[] array = new int[] { 1, 2 }; Method_id_464.Shuffle(array); Assert.Equal(2, array[0]); Assert.Equal(1, array[1]); }
[Fact] public void TestShuffleMultipleElementsPreservesElements() { int[] array = new int[] { 1, 2, 3, 4, 5 }; Method_id_464.Shuffle(array); Assert.Equal(5, array.Length); Assert.Contains(1, array); Assert.Contains(2, array); Assert.Contains(3, array); Assert.Contains(4, array); Assert.Contains(5, array); }

    }
}
