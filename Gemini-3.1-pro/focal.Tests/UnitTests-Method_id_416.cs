using Xunit;

namespace focal.Tests
{
    public class Method_id_416Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPosZeroReturnsFalse() { int[] numbers = new int[] { 1, 2, 3 }; int pos = 0; int i = 1; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] public void TestNumberFoundExactlyIReturnsTrue() { int[] numbers = new int[] { 1, 2, 3 }; int pos = 3; int i = 2; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] public void TestNumberFoundNegativeIReturnsTrue() { int[] numbers = new int[] { 1, -2, 3 }; int pos = 3; int i = 2; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] public void TestNumberNotFoundReturnsFalse() { int[] numbers = new int[] { 1, 2, 3 }; int pos = 3; int i = 4; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] public void TestNumberFoundAfterPosReturnsFalse() { int[] numbers = new int[] { 1, 2, 3, 4 }; int pos = 2; int i = 3; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] public void TestPosGreaterThanArrayLengthThrowsIndexOutOfRangeException() { int[] numbers = new int[] { 1, 2 }; int pos = 5; int i = 3; Assert.Throws<IndexOutOfRangeException>(() => Method_id_416.HasNumber(numbers, pos, i)); }
[Fact] public void TestNullArrayWithPosGreaterThanZeroThrowsNullReferenceException() { int[] numbers = null; int pos = 1; int i = 1; Assert.Throws<NullReferenceException>(() => Method_id_416.HasNumber(numbers, pos, i)); }
[Fact] public void TestNumberIsZeroReturnsTrue() { int[] numbers = new int[] { 1, 0, 3 }; int pos = 3; int i = 0; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }

    }
}
