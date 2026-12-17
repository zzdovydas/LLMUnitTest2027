using Xunit;

namespace focal.Tests
{
    public class Method_id_400Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestContiguousSortedReturnsTrue() { var data = new List<int> { 1, 2, 3, 4 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestContiguousUnsortedReturnsTrue() { var data = new List<int> { 4, 2, 3, 1 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestNonContiguousReturnsFalse() { var data = new List<int> { 1, 2, 4, 5 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] public void TestDuplicatesContiguousReturnsTrue() { var data = new List<int> { 1, 2, 2, 3, 3, 3 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestDuplicatesNonContiguousReturnsFalse() { var data = new List<int> { 1, 1, 3, 3 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] public void TestSingleElementReturnsTrue() { var data = new List<int> { 7 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestNegativeContiguousReturnsTrue() { var data = new List<int> { -1, 0, -2, 1 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestEmptyListThrowsException() { var data = new List<int>(); Assert.ThrowsAny<Exception>(() => Method_id_400.ArrayContiguousIntegers(data)); }
[Fact] public void TestNullListThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_400.ArrayContiguousIntegers(null)); }

    }
}
