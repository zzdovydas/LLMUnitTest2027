using Xunit;

namespace focal.Tests
{
    public class Method_id_475Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestAllApplesLandInsideHouse() { Method_id_475 instance = new Method_id_475(); int houseStart = 5; int houseEnd = 10; int appleTree = 7; int[] apples = new int[] { -2, -1, 0, 1, 2, 3 }; int result = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(6, result); }
[Fact] internal void TestNoApplesLandInsideHouse() { Method_id_475 instance = new Method_id_475(); int houseStart = 5; int houseEnd = 10; int appleTree = 15; int[] apples = new int[] { 1, 2, 3 }; int result = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(0, result); }
[Fact] internal void TestSomeApplesLandInsideHouse() { Method_id_475 instance = new Method_id_475(); int houseStart = 5; int houseEnd = 10; int appleTree = 7; int[] apples = new int[] { -5, -2, 0, 3, 5 }; int result = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(3, result); }
[Fact] internal void TestEmptyApplesArrayReturnsZero() { Method_id_475 instance = new Method_id_475(); int houseStart = 5; int houseEnd = 10; int appleTree = 7; int[] apples = new int[] { }; int result = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(0, result); }
[Fact] internal void TestAppleLandsExactlyAtHouseStart() { Method_id_475 instance = new Method_id_475(); int houseStart = 5; int houseEnd = 10; int appleTree = 7; int[] apples = new int[] { -2 }; int result = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(1, result); }
[Fact] internal void TestAppleLandsExactlyAtHouseEnd() { Method_id_475 instance = new Method_id_475(); int houseStart = 5; int houseEnd = 10; int appleTree = 7; int[] apples = new int[] { 3 }; int result = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(1, result); }
[Fact] internal void TestAppleLandsJustBeforeHouseStart() { Method_id_475 instance = new Method_id_475(); int houseStart = 5; int houseEnd = 10; int appleTree = 7; int[] apples = new int[] { -3 }; int result = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(0, result); }
[Fact] internal void TestAppleLandsJustAfterHouseEnd() { Method_id_475 instance = new Method_id_475(); int houseStart = 5; int houseEnd = 10; int appleTree = 7; int[] apples = new int[] { 4 }; int result = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(0, result); }
[Fact] internal void TestNegativeAppleDistances() { Method_id_475 instance = new Method_id_475(); int houseStart = 5; int houseEnd = 10; int appleTree = 12; int[] apples = new int[] { -7, -5, -2, -1 }; int result = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(3, result); }
[Fact] internal void TestPositiveAppleDistances() { Method_id_475 instance = new Method_id_475(); int houseStart = 5; int houseEnd = 10; int appleTree = 3; int[] apples = new int[] { 2, 3, 4, 7, 8 }; int result = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(3, result); }
[Fact] internal void TestAppleTreeAtHouseStart() { Method_id_475 instance = new Method_id_475(); int houseStart = 5; int houseEnd = 10; int appleTree = 5; int[] apples = new int[] { 0, 1, 5, 6 }; int result = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(3, result); }
[Fact] internal void TestAppleTreeAtHouseEnd() { Method_id_475 instance = new Method_id_475(); int houseStart = 5; int houseEnd = 10; int appleTree = 10; int[] apples = new int[] { 0, -5, -3, 1 }; int result = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(3, result); }
[Fact] internal void TestSingleAppleInside() { Method_id_475 instance = new Method_id_475(); int houseStart = 5; int houseEnd = 10; int appleTree = 7; int[] apples = new int[] { 0 }; int result = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(1, result); }
[Fact] internal void TestSingleAppleOutside() { Method_id_475 instance = new Method_id_475(); int houseStart = 5; int houseEnd = 10; int appleTree = 7; int[] apples = new int[] { 10 }; int result = instance.AppleCount(houseStart, houseEnd, appleTree, apples); Assert.Equal(0, result); }

    }
}
