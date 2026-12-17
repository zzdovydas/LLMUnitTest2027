using Xunit;

namespace focal.Tests
{
    public class Method_id_400Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestContiguousIntegersReturnsTrue() { var data = new List<int> { 1, 2, 3, 4, 5 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestNonContiguousIntegersReturnsFalse() { var data = new List<int> { 1, 2, 4, 5, 6 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] public void TestUnorderedContiguousIntegersReturnsTrue() { var data = new List<int> { 5, 3, 4, 1, 2 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestSingleElementReturnsTrue() { var data = new List<int> { 42 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestDuplicateContiguousIntegersReturnsTrue() { var data = new List<int> { 1, 2, 2, 3, 3, 4 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestDuplicateNonContiguousIntegersReturnsFalse() { var data = new List<int> { 1, 1, 3, 3, 5, 5 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] public void TestNegativeContiguousIntegersReturnsTrue() { var data = new List<int> { -3, -2, -1, 0, 1 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestNegativeNonContiguousIntegersReturnsFalse() { var data = new List<int> { -5, -3, -1, 0, 2 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] public void TestTwoElementsContiguousReturnsTrue() { var data = new List<int> { 10, 11 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestTwoElementsNonContiguousReturnsFalse() { var data = new List<int> { 10, 12 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] public void TestAllDuplicatesReturnsTrue() { var data = new List<int> { 7, 7, 7, 7 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] public void TestLargeGapReturnsFalse() { var data = new List<int> { 1, 2, 3, 100 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }

    }
}
