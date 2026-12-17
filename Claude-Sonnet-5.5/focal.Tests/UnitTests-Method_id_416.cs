using Xunit;

namespace focal.Tests
{
    public class Method_id_416Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPosZeroReturnsFalse() { int[] numbers = new int[] { 1, 2, 3 }; bool result = Method_id_416.HasNumber(numbers, 0, 1); Assert.False(result); }
[Fact] public void TestPositiveMatchReturnsTrue() { int[] numbers = new int[] { 5, 3, 7 }; bool result = Method_id_416.HasNumber(numbers, 3, 3); Assert.True(result); }
[Fact] public void TestNegativeMatchReturnsTrue() { int[] numbers = new int[] { 5, -3, 7 }; bool result = Method_id_416.HasNumber(numbers, 3, 3); Assert.True(result); }
[Fact] public void TestNoMatchReturnsFalse() { int[] numbers = new int[] { 5, 4, 7 }; bool result = Method_id_416.HasNumber(numbers, 3, 3); Assert.False(result); }
[Fact] public void TestMatchBeyondPosIsIgnored() { int[] numbers = new int[] { 5, 4, 3 }; bool result = Method_id_416.HasNumber(numbers, 2, 3); Assert.False(result); }
[Fact] public void TestMatchAtLastIndexWithinPosReturnsTrue() { int[] numbers = new int[] { 5, 4, -3 }; bool result = Method_id_416.HasNumber(numbers, 3, 3); Assert.True(result); }
[Fact] public void TestNegativeSearchValueMatchesPositiveElement() { int[] numbers = new int[] { 2, 3 }; bool result = Method_id_416.HasNumber(numbers, 2, -3); Assert.True(result); }
[Fact] public void TestZeroSearchValueMatchesZeroElement() { int[] numbers = new int[] { 1, 0, 2 }; bool result = Method_id_416.HasNumber(numbers, 3, 0); Assert.True(result); }

    }
}
