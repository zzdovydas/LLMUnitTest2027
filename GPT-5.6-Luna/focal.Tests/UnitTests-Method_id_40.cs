using Xunit;

namespace focal.Tests
{
    public class Method_id_40Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyArrayRemainsEmpty() { var values = Array.Empty<int>(); var expected = Array.Empty<int>(); Method_id_40.InsertionSort(values); Assert.Equal(expected, values); }
[Fact] void TestSingleElementRemainsUnchanged() { var values = new[] { 42 }; var expected = new[] { 42 }; Method_id_40.InsertionSort(values); Assert.Equal(expected, values); }
[Fact] void TestSortedArrayRemainsUnchanged() { var values = new[] { 1, 2, 3, 4, 5 }; var expected = new[] { 1, 2, 3, 4, 5 }; Method_id_40.InsertionSort(values); Assert.Equal(expected, values); }
[Fact] void TestUnsortedArrayIsSorted() { var values = new[] { 5, 2, 4, 1, 3 }; var expected = new[] { 1, 2, 3, 4, 5 }; Method_id_40.InsertionSort(values); Assert.Equal(expected, values); }
[Fact] void TestDuplicateAndExtremeValuesAreSorted() { var values = new[] { int.MaxValue, 0, int.MinValue, int.MaxValue, -1, 0 }; var expected = new[] { int.MinValue, -1, 0, 0, int.MaxValue, int.MaxValue }; Method_id_40.InsertionSort(values); Assert.Equal(expected, values); }
[Fact] void TestNullArrayThrowsNullReferenceException() { Assert.Throws<System.NullReferenceException>(() => Method_id_40.InsertionSort(null)); }

    }
}
