using Xunit;

namespace focal.Tests
{
    public class Method_id_400Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullInputThrowsArgumentNullException() { System.Collections.Generic.List<int> data = null; var exception = Assert.Throws<System.ArgumentNullException>(() => Method_id_400.ArrayContiguousIntegers(data)); Assert.NotNull(exception); }
[Fact] void TestEmptyInputThrowsArgumentOutOfRangeException() { var data = new System.Collections.Generic.List<int>(); var exception = Assert.Throws<System.ArgumentOutOfRangeException>(() => Method_id_400.ArrayContiguousIntegers(data)); Assert.NotNull(exception); }
[Fact] void TestSingleIntegerReturnsTrue() { var data = new System.Collections.Generic.List<int> { 42 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] void TestUnorderedContiguousIntegersReturnTrue() { var data = new System.Collections.Generic.List<int> { 3, 1, 2 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); Assert.Equal(new[] { 1, 2, 3 }, data); }
[Fact] void TestNonContiguousIntegersReturnFalse() { var data = new System.Collections.Generic.List<int> { 4, 1, 3 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] void TestDuplicateContiguousIntegersReturnTrue() { var data = new System.Collections.Generic.List<int> { 3, 1, 2, 3, 2, 1 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); Assert.Equal(new[] { 1, 1, 2, 2, 3, 3 }, data); }
[Fact] void TestDuplicateNonContiguousIntegersReturnFalse() { var data = new System.Collections.Generic.List<int> { 5, 1, 5, 3, 1 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] void TestRepeatedSingleIntegerReturnsTrue() { var data = new System.Collections.Generic.List<int> { -7, -7, -7 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] void TestNegativeUnorderedContiguousIntegersReturnTrue() { var data = new System.Collections.Generic.List<int> { -1, -3, -2 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] void TestNegativeIntegersWithGapReturnFalse() { var data = new System.Collections.Generic.List<int> { -1, -3 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }
[Fact] void TestContiguousIntegersAtMaximumBoundaryReturnTrue() { var data = new System.Collections.Generic.List<int> { System.Int32.MaxValue, System.Int32.MaxValue - 1 }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] void TestContiguousIntegersAtMinimumBoundaryReturnTrue() { var data = new System.Collections.Generic.List<int> { System.Int32.MinValue + 1, System.Int32.MinValue }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.True(result); }
[Fact] void TestMinimumAndMaximumIntegersReturnFalse() { var data = new System.Collections.Generic.List<int> { System.Int32.MaxValue, System.Int32.MinValue }; var result = Method_id_400.ArrayContiguousIntegers(data); Assert.False(result); }

    }
}
