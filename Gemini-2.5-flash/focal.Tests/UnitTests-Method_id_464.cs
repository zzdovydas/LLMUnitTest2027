using Xunit;

namespace focal.Tests
{
    public class Method_id_464Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestShuffleNullArrayThrowsNullReferenceException() { int[] array = null; Assert.Throws<NullReferenceException>(() => Method_id_464.Shuffle(array)); }
[Fact] public void TestShuffleEmptyArrayRemainsEmpty() { int[] array = new int[0]; Method_id_464.Shuffle(array); Assert.Empty(array); }
[Fact] public void TestShuffleSingleElementArrayRemainsUnchanged() { int[] array = new int[] { 5 }; int[] originalArray = (int[])array.Clone(); Method_id_464.Shuffle(array); Assert.Equal(originalArray[0], array[0]); Assert.Single(array); }
[Fact] public void TestShuffleMultipleElementsArrayMaintainsLengthAndContent() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int[] originalArraySorted = array.OrderBy(x => x).ToArray(); int originalLength = array.Length; Method_id_464.Shuffle(array); Assert.Equal(originalLength, array.Length); int[] shuffledArraySorted = array.OrderBy(x => x).ToArray(); Assert.Equal(originalArraySorted, shuffledArraySorted); }

    }
}
