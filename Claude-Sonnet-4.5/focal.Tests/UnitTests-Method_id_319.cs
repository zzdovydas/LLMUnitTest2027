using Xunit;

namespace focal.Tests
{
    public class Method_id_319Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestZeroReturnsTrueAsCubeOfZero() { bool result = Method_id_319.IsPerfectCubeBinarySearch(0); Assert.True(result); }
[Fact] internal void TestOneReturnsTrueAsCubeOfOne() { bool result = Method_id_319.IsPerfectCubeBinarySearch(1); Assert.True(result); }
[Fact] internal void TestEightReturnsTrueAsCubeOfTwo() { bool result = Method_id_319.IsPerfectCubeBinarySearch(8); Assert.True(result); }
[Fact] internal void TestTwentySevenReturnsTrueAsCubeOfThree() { bool result = Method_id_319.IsPerfectCubeBinarySearch(27); Assert.True(result); }
[Fact] internal void TestSixtyFourReturnsTrueAsCubeOfFour() { bool result = Method_id_319.IsPerfectCubeBinarySearch(64); Assert.True(result); }
[Fact] internal void TestOneTwentyFiveReturnsTrueAsCubeOfFive() { bool result = Method_id_319.IsPerfectCubeBinarySearch(125); Assert.True(result); }
[Fact] internal void TestTwoReturnsFalseAsNotPerfectCube() { bool result = Method_id_319.IsPerfectCubeBinarySearch(2); Assert.False(result); }
[Fact] internal void TestSevenReturnsFalseAsNotPerfectCube() { bool result = Method_id_319.IsPerfectCubeBinarySearch(7); Assert.False(result); }
[Fact] internal void TestTenReturnsFalseAsNotPerfectCube() { bool result = Method_id_319.IsPerfectCubeBinarySearch(10); Assert.False(result); }
[Fact] internal void TestNegativeOneReturnsTrueAsCubeOfNegativeOne() { bool result = Method_id_319.IsPerfectCubeBinarySearch(-1); Assert.True(result); }
[Fact] internal void TestNegativeEightReturnsTrueAsCubeOfNegativeTwo() { bool result = Method_id_319.IsPerfectCubeBinarySearch(-8); Assert.True(result); }
[Fact] internal void TestNegativeTwentySevenReturnsTrueAsCubeOfNegativeThree() { bool result = Method_id_319.IsPerfectCubeBinarySearch(-27); Assert.True(result); }
[Fact] internal void TestNegativeTwoReturnsFalseAsNotPerfectCube() { bool result = Method_id_319.IsPerfectCubeBinarySearch(-2); Assert.False(result); }
[Fact] internal void TestNegativeTenReturnsFalseAsNotPerfectCube() { bool result = Method_id_319.IsPerfectCubeBinarySearch(-10); Assert.False(result); }
[Fact] internal void TestLargeNumberOneTwentyFiveReturnsTrueAsCubeOfFive() { bool result = Method_id_319.IsPerfectCubeBinarySearch(125); Assert.True(result); }
[Fact] internal void TestLargeNumberTwoSixteenReturnsTrueAsCubeOfSix() { bool result = Method_id_319.IsPerfectCubeBinarySearch(216); Assert.True(result); }
[Fact] internal void TestLargeNumberOneTwentyFourReturnsFalseAsNotPerfectCube() { bool result = Method_id_319.IsPerfectCubeBinarySearch(124); Assert.False(result); }
[Fact] internal void TestLargeNumberOneTwentySixReturnsFalseAsNotPerfectCube() { bool result = Method_id_319.IsPerfectCubeBinarySearch(126); Assert.False(result); }

    }
}
