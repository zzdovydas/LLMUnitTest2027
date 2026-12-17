using Xunit;

namespace focal.Tests
{
    public class Method_id_424Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_424.Sort(null)); }
[Fact] void TestEmptyArrayRemainsUnchanged() { var array = new int[0]; var expected = new int[0]; Method_id_424.Sort(array); Assert.Equal(expected, array); }
[Fact] void TestSingleElementArrayRemainsUnchanged() { var array = new[] { 42 }; var expected = new[] { 42 }; Method_id_424.Sort(array); Assert.Equal(expected, array); }
[Fact] void TestTwoElementArrayRemainsUnchangedWhenAlreadySorted() { var array = new[] { -3, 7 }; var expected = new[] { -3, 7 }; Method_id_424.Sort(array); Assert.Equal(expected, array); }
[Fact] void TestThreeElementArraySortsWithInsertionShifts() { var array = new[] { 3, 1, 2 }; var expected = new[] { 1, 2, 3 }; Method_id_424.Sort(array); Assert.Equal(expected, array); }
[Fact] void TestAlreadySortedArrayPreservesOrder() { var array = new[] { -5, 0, 4, 9 }; var expected = new[] { -5, 0, 4, 9 }; Method_id_424.Sort(array); Assert.Equal(expected, array); }
[Fact] void TestDuplicateAndNegativeValuesSortCorrectly() { var array = new[] { 4, -1, 4, 0, -1, 2 }; var expected = new[] { -1, -1, 0, 2, 4, 4 }; Method_id_424.Sort(array); Assert.Equal(expected, array); }
[Fact] void TestNineElementArrayUsesMultipleShellGaps() { var array = new[] { 9, 8, 7, 6, 5, 4, 3, 2, 1 }; var expected = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }; Method_id_424.Sort(array); Assert.Equal(expected, array); }
[Fact] void TestAllEqualValuesRemainUnchanged() { var array = new[] { 6, 6, 6, 6, 6 }; var expected = new[] { 6, 6, 6, 6, 6 }; Method_id_424.Sort(array); Assert.Equal(expected, array); }

    }
}
