using Xunit;

namespace focal.Tests
{
    public class Method_id_475Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyApplesReturnsZero() { var obj = new Method_id_475(); int result = obj.AppleCount(5, 10, 7, new int[0]); Assert.Equal(0, result); }
[Fact] public void TestAllApplesInRangeReturnsAll() { var obj = new Method_id_475(); int result = obj.AppleCount(5, 10, 7, new int[] { -1, 0, 1, 2 }); Assert.Equal(4, result); }
[Fact] public void TestNoApplesInRangeReturnsZero() { var obj = new Method_id_475(); int result = obj.AppleCount(5, 10, 7, new int[] { -10, 20, 5, -3 }); Assert.Equal(0, result); }
[Fact] public void TestSomeApplesInRangeReturnsPartialCount() { var obj = new Method_id_475(); int result = obj.AppleCount(5, 10, 7, new int[] { -5, -2, 0, 3, 4, 10 }); Assert.Equal(3, result); }
[Fact] public void TestBoundaryPositionsAreInclusive() { var obj = new Method_id_475(); int result = obj.AppleCount(5, 10, 7, new int[] { -2, 3 }); Assert.Equal(2, result); }
[Fact] public void TestPositionJustBelowStartNotCounted() { var obj = new Method_id_475(); int result = obj.AppleCount(5, 10, 7, new int[] { -3 }); Assert.Equal(0, result); }
[Fact] public void TestPositionJustAboveEndNotCounted() { var obj = new Method_id_475(); int result = obj.AppleCount(5, 10, 7, new int[] { 4 }); Assert.Equal(0, result); }
[Fact] public void TestNullApplesThrowsNullReferenceException() { var obj = new Method_id_475(); Assert.Throws<NullReferenceException>(() => obj.AppleCount(5, 10, 7, null)); }

    }
}
