using Xunit;

namespace focal.Tests
{
    public class Method_id_26Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArray() { int[] input = new int[0]; Method_id_26.Sort(input); Assert.Empty(input); }
[Fact] public void TestSingleElementArray() { int[] input = new int[] { 42 }; Method_id_26.Sort(input); Assert.Equal(new int[] { 42 }, input); }
[Fact] public void TestAlreadySortedArray() { int[] input = new int[] { 1, 2, 3, 4, 5 }; Method_id_26.Sort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, input); }
[Fact] public void TestReversedArray() { int[] input = new int[] { 5, 4, 3, 2, 1 }; Method_id_26.Sort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, input); }
[Fact] public void TestRandomOrderArray() { int[] input = new int[] { 3, 1, 4, 5, 2 }; Method_id_26.Sort(input); Assert.Equal(new int[] { 1, 2, 3, 4, 5 }, input); }
[Fact] public void TestArrayWithDuplicates() { int[] input = new int[] { 4, 2, 2, 5, 3, 3, 1 }; Method_id_26.Sort(input); Assert.Equal(new int[] { 1, 2, 2, 3, 3, 4, 5 }, input); }
[Fact] public void TestArrayWithNegativeNumbers() { int[] input = new int[] { -2, -5, 3, 0, 2 }; Method_id_26.Sort(input); Assert.Equal(new int[] { -5, -2, 0, 2, 3 }, input); }

    }
}
