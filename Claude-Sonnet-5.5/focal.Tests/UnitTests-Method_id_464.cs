using Xunit;

namespace focal.Tests
{
    public class Method_id_464Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayDoesNotThrow() { int[] array = new int[0]; Method_id_464.Shuffle(array); Assert.Empty(array); }
[Fact] public void TestSingleElementArrayUnchanged() { int[] array = new int[] { 5 }; Method_id_464.Shuffle(array); Assert.Equal(new int[] { 5 }, array); }
[Fact] public void TestTwoElementArrayContainsSameElements() { int[] array = new int[] { 1, 2 }; Method_id_464.Shuffle(array); Assert.Equal(2, array.Length); Assert.Equal(new int[] { 1, 2 }, array.OrderBy(x => x).ToArray()); }
[Fact] public void TestTwoElementArrayIsSwapped() { int[] array = new int[] { 1, 2 }; Method_id_464.Shuffle(array); Assert.Equal(new int[] { 2, 1 }, array); }
[Fact] public void TestMultipleElementsPreservesElementsAndLength() { int[] original = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }; int[] array = (int[])original.Clone(); Method_id_464.Shuffle(array); Assert.Equal(original.Length, array.Length); Assert.Equal(original, array.OrderBy(x => x).ToArray()); }
[Fact] public void TestDuplicateElementsPreservesMultiset() { int[] original = new int[] { 3, 3, 1, 1, 2, 2, 3 }; int[] array = (int[])original.Clone(); Method_id_464.Shuffle(array); Assert.Equal(original.OrderBy(x => x).ToArray(), array.OrderBy(x => x).ToArray()); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_464.Shuffle(null)); }
[Fact] public void TestLargeArrayMovesFirstElementEventually() { int[] original = Enumerable.Range(0, 100).ToArray(); int[] array = (int[])original.Clone(); Method_id_464.Shuffle(array); Assert.Equal(original, array.OrderBy(x => x).ToArray()); Assert.False(array.SequenceEqual(original)); }

    }
}
