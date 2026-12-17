using Xunit;

namespace focal.Tests
{
    public class Method_id_8Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayRemainsEmpty() { var values = Array.Empty<int>(); Method_id_8.Selection_Sort(values); Assert.Empty(values); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { var values = new[] { 42 }; Method_id_8.Selection_Sort(values); Assert.Equal(new[] { 42 }, values); }
[Fact] public void TestAlreadySortedArrayRemainsSorted() { var values = new[] { 1, 2, 3, 4, 5 }; Method_id_8.Selection_Sort(values); Assert.Equal(new[] { 1, 2, 3, 4, 5 }, values); }
[Fact] public void TestReverseSortedArrayIsSorted() { var values = new[] { 5, 4, 3, 2, 1 }; Method_id_8.Selection_Sort(values); Assert.Equal(new[] { 1, 2, 3, 4, 5 }, values); }
[Fact] public void TestUnsortedArrayWithDuplicatesAndNegativeValuesIsSorted() { var values = new[] { 3, -1, 3, 0, -1, 2 }; Method_id_8.Selection_Sort(values); Assert.Equal(new[] { -1, -1, 0, 2, 3, 3 }, values); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_8.Selection_Sort(null)); }

    }
}
