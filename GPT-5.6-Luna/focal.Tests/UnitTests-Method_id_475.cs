using Xunit;

namespace focal.Tests
{
    public class Method_id_475Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestApplePositionsInsideAndOutsideHouse() { var sut = new Method_id_475(); var apples = new[] { -6, -5, 0, 5, 6 }; var result = sut.AppleCount(10, 20, 15, apples); Assert.Equal(3, result); }
[Fact] void TestEmptyApplesReturnsZero() { var sut = new Method_id_475(); var apples = Array.Empty<int>(); var result = sut.AppleCount(10, 20, 15, apples); Assert.Equal(0, result); }
[Fact] void TestNullApplesThrowsArgumentNullException() { var sut = new Method_id_475(); Assert.Throws<ArgumentNullException>(() => sut.AppleCount(10, 20, 15, null)); }
[Fact] void TestReversedHouseRangeReturnsZero() { var sut = new Method_id_475(); var apples = new[] { -10, 0, 10 }; var result = sut.AppleCount(20, 10, 15, apples); Assert.Equal(0, result); }

    }
}
