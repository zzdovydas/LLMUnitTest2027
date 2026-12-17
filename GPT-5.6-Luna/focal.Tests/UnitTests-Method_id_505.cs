using Xunit;

namespace focal.Tests
{
    public class Method_id_505Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsMinusOne() { var arr = new int[0]; var target = 5; var actual = Method_id_505.Search(arr, target); Assert.Equal(-1, actual); }
[Fact] public void TestSingleElementTargetFoundReturnsItsIndex() { var arr = new[] { 7 }; var target = 7; var actual = Method_id_505.Search(arr, target); Assert.Equal(0, actual); }
[Fact] public void TestSingleElementTargetGreaterReturnsMinusOne() { var arr = new[] { 7 }; var target = 8; var actual = Method_id_505.Search(arr, target); Assert.Equal(-1, actual); }
[Fact] public void TestSingleElementTargetLessReturnsMinusOne() { var arr = new[] { 7 }; var target = 6; var actual = Method_id_505.Search(arr, target); Assert.Equal(-1, actual); }
[Fact] public void TestTargetAtInitialMiddleReturnsItsIndex() { var arr = new[] { 1, 3, 5, 7, 9 }; var target = 5; var actual = Method_id_505.Search(arr, target); Assert.Equal(2, actual); }
[Fact] public void TestTargetAtFirstElementReturnsItsIndex() { var arr = new[] { 1, 3, 5, 7, 9 }; var target = 1; var actual = Method_id_505.Search(arr, target); Assert.Equal(0, actual); }
[Fact] public void TestTargetAtLastElementReturnsItsIndex() { var arr = new[] { 1, 3, 5, 7, 9 }; var target = 9; var actual = Method_id_505.Search(arr, target); Assert.Equal(4, actual); }
[Fact] public void TestTargetAbsentBetweenValuesReturnsMinusOne() { var arr = new[] { 1, 3, 5, 7, 9 }; var target = 6; var actual = Method_id_505.Search(arr, target); Assert.Equal(-1, actual); }
[Fact] public void TestTargetBelowMinimumReturnsMinusOne() { var arr = new[] { 1, 3, 5, 7, 9 }; var target = 0; var actual = Method_id_505.Search(arr, target); Assert.Equal(-1, actual); }
[Fact] public void TestTargetAboveMaximumReturnsMinusOne() { var arr = new[] { 1, 3, 5, 7, 9 }; var target = 10; var actual = Method_id_505.Search(arr, target); Assert.Equal(-1, actual); }
[Fact] public void TestDuplicateTargetReturnsMatchingIndex() { var arr = new[] { 1, 2, 2, 2, 4 }; var target = 2; var actual = Method_id_505.Search(arr, target); Assert.Equal(2, actual); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] arr = null; var target = 1; var exception = Assert.Throws<NullReferenceException>(() => Method_id_505.Search(arr, target)); Assert.NotNull(exception); }

    }
}
