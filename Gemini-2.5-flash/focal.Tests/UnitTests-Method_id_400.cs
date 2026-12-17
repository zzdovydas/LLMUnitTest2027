using Xunit;

namespace focal.Tests
{
    public class Method_id_400Tests
    {
        // Generated tests will be inserted below.
[Fact] public void TestEmptyListThrowsArgumentOutOfRangeException() { List<int> data = new List<int>(); Assert.Throws<System.ArgumentOutOfRangeException>(() => Method_id_400.ArrayContiguousIntegers(data)); }
[Fact] public void TestSingleElementListReturnsTrue() { List<int> data = new List<int> { 5 }; bool result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestContiguousPositiveNumbersReturnsTrue() { List<int> data = new List<int> { 1, 3, 2 }; bool result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestNonContiguousPositiveNumbersReturnsFalse() { List<int> data = new List<int> { 1, 5, 2 }; bool result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] public void TestContiguousWithDuplicatesReturnsTrue() { List<int> data = new List<int> { 1, 2, 2, 3 }; bool result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestNonContiguousWithDuplicatesReturnsFalse() { List<int> data = new List<int> { 1, 2, 4, 4 }; bool result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] public void TestContiguousNegativeNumbersReturnsTrue() { List<int> data = new List<int> { -2, -1, 0 }; bool result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestNonContiguousNegativeNumbersReturnsFalse() { List<int> data = new List<int> { -5, -3, -1 }; bool result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] public void TestContiguousMixedNumbersReturnsTrue() { List<int> data = new List<int> { -1, 1, 0 }; bool result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestNonContiguousMixedNumbersReturnsFalse() { List<int> data = new List<int> { -1, 2, 0 }; bool result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] public void TestLargeRangeContiguousReturnsTrue() { List<int> data = new List<int> { 100, 101, 102, 103, 104 }; bool result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestLargeRangeNonContiguousReturnsFalse() { List<int> data = new List<int> { 100, 101, 103, 104 }; bool result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }

    }
}
