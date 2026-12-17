using Xunit;

namespace focal.Tests
{
    public class Method_id_416Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestHasNumberReturnsFalseWhenArrayIsEmpty() { int[] numbers = new int[0]; int pos = 0; int i = 5; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] public void TestHasNumberReturnsFalseWhenPosIsZero() { int[] numbers = new int[] { 1, 2, 3}; int pos = 0; int i = 2; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] public void TestHasNumberReturnsTrueWhenNumberPresent() { int[] numbers = new int[] { 3, 5, 7}; int pos = 3; int i = 5; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] public void TestHasNumberReturnsTrueWhenNegativeNumberPresent() { int[] numbers = new int[] {-4, 2, 6}; int pos = 3; int i = 4; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] public void TestHasNumberReturnsFalseWhenNumberNotPresent() { int[] numbers = new int[] {1, 2, 3, 4}; int pos = 4; int i = 5; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] public void TestHasNumberOnlyChecksUpToPos() { int[] numbers = new int[] {1, 2, 3, 4, 5}; int pos = 3; int i = 5; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] public void TestHasNumberReturnsTrueForZeroInput() { int[] numbers = new int[] {0, 1, 2}; int pos = 3; int i = 0; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }

    }
}
