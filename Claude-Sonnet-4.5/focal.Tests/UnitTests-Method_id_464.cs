using Xunit;

namespace focal.Tests
{
    public class Method_id_464Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestShuffleWithEmptyArray() { int[] array = new int[0]; Method_id_464.Shuffle(array); Assert.Empty(array); }
[Fact] internal void TestShuffleWithSingleElementArray() { int[] array = new int[] { 1 }; Method_id_464.Shuffle(array); Assert.Single(array); Assert.Equal(1, array[0]); }
[Fact] internal void TestShuffleWithTwoElementArray() { int[] array = new int[] { 1, 2 }; int[] original = (int[])array.Clone(); Method_id_464.Shuffle(array); Assert.Equal(2, array.Length); Assert.Contains(original[0], array); Assert.Contains(original[1], array); }
[Fact] internal void TestShuffleWithMultipleElements() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int[] original = (int[])array.Clone(); Method_id_464.Shuffle(array); Assert.Equal(5, array.Length); foreach (int element in original) { Assert.Contains(element, array); } }
[Fact] internal void TestShufflePreservesAllElements() { int[] array = new int[] { 10, 20, 30, 40, 50, 60 }; int sumBefore = array.Sum(); Method_id_464.Shuffle(array); int sumAfter = array.Sum(); Assert.Equal(sumBefore, sumAfter); Assert.Equal(6, array.Length); }
[Fact] internal void TestShuffleWithNegativeNumbers() { int[] array = new int[] { -1, -2, -3, -4 }; int[] original = (int[])array.Clone(); Method_id_464.Shuffle(array); Assert.Equal(4, array.Length); foreach (int element in original) { Assert.Contains(element, array); } }
[Fact] internal void TestShuffleWithDuplicateElements() { int[] array = new int[] { 1, 1, 2, 2, 3 }; int[] original = (int[])array.Clone(); Method_id_464.Shuffle(array); Assert.Equal(5, array.Length); Assert.Equal(original.OrderBy(x => x), array.OrderBy(x => x)); }

    }
}
