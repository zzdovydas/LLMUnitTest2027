using Xunit;

namespace focal.Tests
{
    public class Method_id_383Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestMergesInterleavedArrays() {
    var arr1 = new[] { 1, 3, 5 };
    var arr2 = new[] { 2, 4, 6 };
    var result = new int[6];
    var expected = new[] { 1, 2, 3, 4, 5, 6 };

    Method_id_383.mergeArrays(arr1, arr2, arr1.Length, arr2.Length, result);

    Assert.Equal(expected, result);
}
[Fact]
void TestMergesArraysWithFirstArrayRemaining() {
    var arr1 = new[] { 1, 2, 8, 9 };
    var arr2 = new[] { 3, 4 };
    var result = new int[6];
    var expected = new[] { 1, 2, 3, 4, 8, 9 };

    Method_id_383.mergeArrays(arr1, arr2, arr1.Length, arr2.Length, result);

    Assert.Equal(expected, result);
}
[Fact]
void TestMergesArraysWithSecondArrayRemaining() {
    var arr1 = new[] { 5, 6 };
    var arr2 = new[] { 1, 2, 7, 8 };
    var result = new int[6];
    var expected = new[] { 1, 2, 5, 6, 7, 8 };

    Method_id_383.mergeArrays(arr1, arr2, arr1.Length, arr2.Length, result);

    Assert.Equal(expected, result);
}
[Fact]
void TestMergesEqualElementsUsingSecondArrayBranch() {
    var arr1 = new[] { 1, 2, 4 };
    var arr2 = new[] { 1, 2, 3 };
    var result = new int[6];
    var expected = new[] { 1, 1, 2, 2, 3, 4 };

    Method_id_383.mergeArrays(arr1, arr2, arr1.Length, arr2.Length, result);

    Assert.Equal(expected, result);
}
[Fact]
void TestMergesWhenFirstArrayIsEmpty() {
    var arr1 = Array.Empty<int>();
    var arr2 = new[] { 1, 2, 3 };
    var result = new int[3];
    var expected = new[] { 1, 2, 3 };

    Method_id_383.mergeArrays(arr1, arr2, 0, arr2.Length, result);

    Assert.Equal(expected, result);
}
[Fact]
void TestMergesWhenSecondArrayIsEmpty() {
    var arr1 = new[] { 1, 2, 3 };
    var arr2 = Array.Empty<int>();
    var result = new int[3];
    var expected = new[] { 1, 2, 3 };

    Method_id_383.mergeArrays(arr1, arr2, arr1.Length, 0, result);

    Assert.Equal(expected, result);
}
[Fact]
void TestMergesWhenBothArraysAreEmpty() {
    var arr1 = Array.Empty<int>();
    var arr2 = Array.Empty<int>();
    var result = Array.Empty<int>();
    var expected = Array.Empty<int>();

    Method_id_383.mergeArrays(arr1, arr2, 0, 0, result);

    Assert.Equal(expected, result);
}

    }
}
