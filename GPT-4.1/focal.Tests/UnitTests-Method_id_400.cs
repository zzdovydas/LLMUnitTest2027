using Xunit;

namespace focal.Tests
{
    public class Method_id_400Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestContiguousIntegersReturnsTrue() { var data = new List<int> { 4, 2, 3, 5 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestNonContiguousIntegersReturnsFalse() { var data = new List<int> { 1, 2, 4, 5 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] public void TestSingleElementListReturnsTrue() { var data = new List<int> { 7 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestListWithDuplicatesAndContiguousReturnsTrue() { var data = new List<int> { 2, 2, 3, 4, 5 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestListWithDuplicatesAndNonContiguousReturnsFalse() { var data = new List<int> { 1, 2, 2, 4, 5, 5 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] public void TestEmptyListThrowsArgumentOutOfRangeException() { var data = new List<int>(); Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_400.ArrayContiguousIntegers(data)); }

    }
}
