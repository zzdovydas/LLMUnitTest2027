using Xunit;

namespace focal.Tests
{
    public class Method_id_506Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestTargetAtFirstPositionReturnsZero() { var arr = new[] { 7, 3, 9 }; var target = 7; var result = Method_id_506.Search(arr, target); Assert.Equal(0, result); }
[Fact] void TestTargetAtMiddlePositionReturnsMiddleIndex() { var arr = new[] { 7, 3, 9 }; var target = 3; var result = Method_id_506.Search(arr, target); Assert.Equal(1, result); }
[Fact] void TestTargetAtLastPositionReturnsLastIndex() { var arr = new[] { 7, 3, 9 }; var target = 9; var result = Method_id_506.Search(arr, target); Assert.Equal(2, result); }
[Fact] void TestMissingTargetReturnsNegativeOne() { var arr = new[] { 7, 3, 9 }; var target = 5; var result = Method_id_506.Search(arr, target); Assert.Equal(-1, result); }
[Fact] void TestEmptyArrayReturnsNegativeOne() { var arr = Array.Empty<int>(); var target = 5; var result = Method_id_506.Search(arr, target); Assert.Equal(-1, result); }
[Fact] void TestDuplicateTargetReturnsFirstIndex() { var arr = new[] { 4, 8, 4, 4 }; var target = 4; var result = Method_id_506.Search(arr, target); Assert.Equal(0, result); }
[Fact] void TestSingleElementArrayReturnsZeroWhenTargetMatches() { var arr = new[] { 12 }; var target = 12; var result = Method_id_506.Search(arr, target); Assert.Equal(0, result); }
[Fact] void TestNullArrayThrowsNullReferenceException() { int[] arr = null!; var target = 1; var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_506.Search(arr, target)); Assert.NotNull(exception); }

    }
}
