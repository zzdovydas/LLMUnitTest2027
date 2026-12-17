using Xunit;

namespace focal.Tests
{
    public class Method_id_416Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPosIsZeroReturnsFalse() { int[] numbers = {1, 2, 3}; int pos = 0; int i = 1; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] public void TestPosIsNegativeReturnsFalse() { int[] numbers = {1, 2, 3}; int pos = -1; int i = 1; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] public void TestNoMatchFoundInArraySectionReturnsFalse() { int[] numbers = {1, 2, 3, 4, 5}; int pos = 3; int i = 6; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] public void TestExactMatchPositiveIAtBeginningReturnsTrue() { int[] numbers = {10, 20, 30}; int pos = 3; int i = 10; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] public void TestExactMatchPositiveIInMiddleReturnsTrue() { int[] numbers = {10, 20, 30}; int pos = 3; int i = 20; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] public void TestExactMatchPositiveIAtEndReturnsTrue() { int[] numbers = {10, 20, 30}; int pos = 3; int i = 30; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] public void TestNegativeIMatchAtBeginningReturnsTrue() { int[] numbers = {-10, 20, 30}; int pos = 3; int i = 10; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] public void TestNegativeIMatchInMiddleReturnsTrue() { int[] numbers = {10, -20, 30}; int pos = 3; int i = 20; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] public void TestNegativeIMatchAtEndReturnsTrue() { int[] numbers = {10, 20, -30}; int pos = 3; int i = 30; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] public void TestNegativeIAndNegativeMatchAtBeginningReturnsTrue() { int[] numbers = {-10, 20, 30}; int pos = 3; int i = -10; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] public void TestZeroIAndZeroMatchReturnsTrue() { int[] numbers = {1, 0, 2}; int pos = 3; int i = 0; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.True(result); }
[Fact] public void TestZeroIAndNoZeroMatchReturnsFalse() { int[] numbers = {1, 2, 3}; int pos = 3; int i = 0; bool result = Method_id_416.HasNumber(numbers, pos, i); Assert.False(result); }
[Fact] public void TestNullNumbersArrayWithPositivePosThrowsNullReferenceException() { int[] numbers = null; int pos = 1; int i = 1; Assert.Throws<NullReferenceException>(() => Method_id_416.HasNumber(numbers, pos, i)); }

    }
}
