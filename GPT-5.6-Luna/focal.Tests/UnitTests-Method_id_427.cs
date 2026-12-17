using Xunit;

namespace focal.Tests
{
    public class Method_id_427Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullArrayThrowsNullReferenceException() { int[] arr = null; System.Action act = () => Method_id_427.Sort(arr); Assert.Throws<System.NullReferenceException>(act); }
[Fact] public void TestEmptyArrayRemainsEmpty() { int[] arr = new int[0]; Method_id_427.Sort(arr); Assert.Empty(arr); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { int[] arr = new[] { 42 }; Method_id_427.Sort(arr); Assert.Equal(new[] { 42 }, arr); }
[Fact] public void TestAlreadySortedArrayRemainsUnchanged() { int[] arr = new[] { -3, -1, 0, 2, 5 }; Method_id_427.Sort(arr); Assert.Equal(new[] { -3, -1, 0, 2, 5 }, arr); }
[Fact] public void TestReverseSortedArrayIsSorted() { int[] arr = new[] { 5, 4, 3, 2, 1 }; Method_id_427.Sort(arr); Assert.Equal(new[] { 1, 2, 3, 4, 5 }, arr); }
[Fact] public void TestMixedValuesAndDuplicatesAreSorted() { int[] arr = new[] { 5, -1, 3, 3, 0, -2, 5 }; Method_id_427.Sort(arr); Assert.Equal(new[] { -2, -1, 0, 3, 3, 5, 5 }, arr); }
[Fact] public void TestAllEqualElementsRemainUnchanged() { int[] arr = new[] { 7, 7, 7, 7 }; Method_id_427.Sort(arr); Assert.Equal(new[] { 7, 7, 7, 7 }, arr); }
[Fact] public void TestIntegerBoundaryValuesAreSorted() { int[] arr = new[] { int.MaxValue, int.MinValue, 0, int.MaxValue, int.MinValue }; Method_id_427.Sort(arr); Assert.Equal(new[] { int.MinValue, int.MinValue, 0, int.MaxValue, int.MaxValue }, arr); }

    }
}
