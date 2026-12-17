using Xunit;

namespace focal.Tests
{
    public class Method_id_475Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void AppleCountReturnsZeroForEmptyApplesArray() { Method_id_475 instance = new Method_id_475(); int houseStart = 7; int houseEnd = 10; int appleTree = 4; int[] apples = new int[0]; int actualCount = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(0, actualCount); }
[Fact] public void AppleCountReturnsCorrectCountWhenAllApplesLandInsideRange() { Method_id_475 instance = new Method_id_475(); int houseStart = 7; int houseEnd = 10; int appleTree = 4; int[] apples = { 2, 3, 6 }; int actualCount = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(2, actualCount); }
[Fact] public void AppleCountReturnsZeroWhenAllApplesLandOutsideRangeLeft() { Method_id_475 instance = new Method_id_475(); int houseStart = 7; int houseEnd = 10; int appleTree = 4; int[] apples = { -5, -4, -3 }; int actualCount = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(0, actualCount); }
[Fact] public void AppleCountReturnsZeroWhenAllApplesLandOutsideRangeRight() { Method_id_475 instance = new Method_id_475(); int houseStart = 7; int houseEnd = 10; int appleTree = 4; int[] apples = { 7, 8, 9 }; int actualCount = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(0, actualCount); }
[Fact] public void AppleCountIncludesApplesLandingExactlyOnHouseStartAndEnd() { Method_id_475 instance = new Method_id_475(); int houseStart = 7; int houseEnd = 10; int appleTree = 5; int[] apples = { 2, 5 }; int actualCount = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(2, actualCount); }
[Fact] public void AppleCountHandlesSinglePointHouseRange() { Method_id_475 instance = new Method_id_475(); int houseStart = 7; int houseEnd = 7; int appleTree = 5; int[] apples = { 2, 1, 3 }; int actualCount = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(1, actualCount); }
[Fact] public void AppleCountHandlesNegativeCoordinatesForHouseAndTree() { Method_id_475 instance = new Method_id_475(); int houseStart = -10; int houseEnd = -5; int appleTree = -15; int[] apples = { 5, 8, 10 }; int actualCount = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(3, actualCount); }
[Fact] public void AppleCountHandlesNegativeAppleDistances() { Method_id_475 instance = new Method_id_475(); int houseStart = 7; int houseEnd = 10; int appleTree = 15; int[] apples = { -8, -5, -7 }; int actualCount = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(3, actualCount); }

    }
}
