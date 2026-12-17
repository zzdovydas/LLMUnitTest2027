using Xunit;

namespace focal.Tests
{
    public class Method_id_41Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { int[] input = null; Assert.Throws<NullReferenceException>(() => Method_id_41.BubbleSort(input)); }
[Fact] public void TestEmptyArrayRemainsEmpty() { int[] input = new int[0]; Method_id_41.BubbleSort(input); Assert.Empty(input); }
[Fact] public void TestSingleElementArrayRemainsSame() { int[] input = new int[] { 5 }; Method_id_41.BubbleSort(input); Assert.Equal(new int[] { 5 }, input); }
[Fact] public void TestUnsortedArrayIsSorted() { int[] input = new int[] { 3, 1, 4, 2 }; Method_id_41.BubbleSort(input); Assert.Equal(new int[] { 1, 2, 3, 4 }, input); }

    }
}
