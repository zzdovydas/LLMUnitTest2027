using Xunit;

namespace focal.Tests
{
    public class Method_id_464Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ShuffleArrayWithMultipleElementsShufflesArray() { int[] original = new int[] {1, 2, 3, 4, 5}; int[] array = (int[])original.Clone(); Method_id_464.Shuffle(array); Assert.Equal(original.Length, array.Length); Assert.True(array.All(item => original.Contains(item))); }
[Fact] public void ShuffleArrayWithSingleElementRemainsUnchanged() { int[] array = new int[] {42}; Method_id_464.Shuffle(array); Assert.Single(array); Assert.Equal(42, array[0]); }
[Fact] public void ShuffleEmptyArrayRemainsUnchanged() { int[] array = new int[0]; Method_id_464.Shuffle(array); Assert.Empty(array); }

    }
}
