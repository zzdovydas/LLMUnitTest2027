using Xunit;

namespace focal.Tests
{
    public class Method_id_400Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestContiguousIntegersReturnsTrue() { var data = new List<int> { 3, 1, 2 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestContiguousIntegersWithDuplicatesReturnsTrue() { var data = new List<int> { 4, 2, 3, 2, 4 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestNonContiguousIntegersReturnsFalse() { var data = new List<int> { 1, 2, 4 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] public void TestSingleElementReturnsTrue() { var data = new List<int> { 5 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestEmptyListThrowsArgumentOutOfRangeException() { var data = new List<int>(); Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_400.ArrayContiguousIntegers(data)); }
[Fact] public void TestNullListThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_400.ArrayContiguousIntegers(null)); }

    }
}
