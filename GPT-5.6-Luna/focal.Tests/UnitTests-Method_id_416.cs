using Xunit;

namespace focal.Tests
{
    public class Method_id_416Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestZeroPositionReturnsFalse() { int[] numbers = new[] { 4, -4 }; int pos = 0; int i = 4; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] void TestNegativePositionReturnsFalse() { int[] numbers = new[] { 4, -4 }; int pos = -1; int i = 4; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] void TestEmptyArrayReturnsFalse() { int[] numbers = Array.Empty<int>(); int pos = 0; int i = 7; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] void TestMatchingNumberReturnsTrue() { int[] numbers = new[] { 1, 8, -3 }; int pos = 3; int i = 8; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] void TestMatchingOppositeNumberReturnsTrue() { int[] numbers = new[] { 1, -8, 3 }; int pos = 3; int i = 8; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] void TestNoMatchingNumberReturnsFalse() { int[] numbers = new[] { 1, 2, -3 }; int pos = 3; int i = 8; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] void TestNumbersAfterPositionAreIgnored() { int[] numbers = new[] { 1, 8 }; int pos = 1; int i = 8; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] void TestNullNumbersWithZeroPositionReturnsFalse() { int[] numbers = null; int pos = 0; int i = 8; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] void TestNullNumbersWithPositivePositionThrowsNullReferenceException() { int[] numbers = null; int pos = 1; int i = 8; NullReferenceException exception = Assert.Throws<NullReferenceException>(() => Method_id_416.HasNumber(numbers, pos, i)); Assert.NotNull(exception); }
[Fact] void TestPositionBeyondArrayLengthThrowsIndexOutOfRangeException() { int[] numbers = new[] { 1 }; int pos = 2; int i = 8; IndexOutOfRangeException exception = Assert.Throws<IndexOutOfRangeException>(() => Method_id_416.HasNumber(numbers, pos, i)); Assert.NotNull(exception); }

    }
}
