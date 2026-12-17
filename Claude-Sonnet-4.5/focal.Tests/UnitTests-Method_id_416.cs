using Xunit;

namespace focal.Tests
{
    public class Method_id_416Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestHasNumberFoundAtFirstPosition() { int[] numbers = new int[] { 5, 3, 7 }; int pos = 3; int i = 5; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] internal void TestHasNumberFoundAtMiddlePosition() { int[] numbers = new int[] { 1, 2, 3, 4 }; int pos = 4; int i = 3; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] internal void TestHasNumberFoundAtLastCheckedPosition() { int[] numbers = new int[] { 10, 20, 30 }; int pos = 3; int i = 30; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] internal void TestHasNumberNotFound() { int[] numbers = new int[] { 1, 2, 3, 4 }; int pos = 4; int i = 5; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] internal void TestHasNumberFoundWithNegativeMatch() { int[] numbers = new int[] { -5, 3, 7 }; int pos = 3; int i = 5; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] internal void TestHasNumberFoundWithPositiveMatchForNegativeInput() { int[] numbers = new int[] { 5, 3, 7 }; int pos = 3; int i = -5; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] internal void TestHasNumberWithZeroPos() { int[] numbers = new int[] { 1, 2, 3 }; int pos = 0; int i = 1; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] internal void TestHasNumberWithPosLessThanArrayLength() { int[] numbers = new int[] { 1, 2, 3, 4, 5 }; int pos = 3; int i = 4; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] internal void TestHasNumberWithNegativeNumberInArray() { int[] numbers = new int[] { -1, -2, -3 }; int pos = 3; int i = 2; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] internal void TestHasNumberWithZeroValue() { int[] numbers = new int[] { 0, 1, 2 }; int pos = 3; int i = 0; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] internal void TestHasNumberEmptyRange() { int[] numbers = new int[] { 1, 2, 3 }; int pos = 0; int i = 5; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }

    }
}
