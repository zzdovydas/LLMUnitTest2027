using Xunit;

namespace focal.Tests
{
    public class Method_id_475Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestApplesInsideHouseRangeReturnsCount() { var obj = new Method_id_475(); int houseStart = 7; int houseEnd = 11; int appleTree = 5; int[] apples = new int[] { -2, 2, 1, 5, -6 }; int result = obj.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(2, result); }
[Fact] public void TestNoApplesInsideHouseRangeReturnsZero() { var obj = new Method_id_475(); int houseStart = 7; int houseEnd = 11; int appleTree = 15; int[] apples = new int[] { 1, 2, 3 }; int result = obj.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(0, result); }
[Fact] public void TestEmptyApplesArrayReturnsZero() { var obj = new Method_id_475(); int houseStart = 7; int houseEnd = 11; int appleTree = 5; int[] apples = new int[0]; int result = obj.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(0, result); }
[Fact] public void TestApplesExactlyOnHouseBoundariesReturnsCount() { var obj = new Method_id_475(); int houseStart = 7; int houseEnd = 11; int appleTree = 5; int[] apples = new int[] { 2, 6 }; int result = obj.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(2, result); }
[Fact] public void TestNullApplesArrayThrowsNullReferenceException() { var obj = new Method_id_475(); int houseStart = 7; int houseEnd = 11; int appleTree = 5; int[] apples = null; Assert.Throws<System.NullReferenceException>(() => obj.AppleCount(houseStart, houseEnd, appleTree, apples)); }

    }
}
