using Xunit;

namespace focal.Tests
{
    public class Method_id_433Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFindTheDuplicateForSmallestArray() { int[] nums = {1, 1}; int expected = 1; int actual = Method_id_433.FindTheDuplicate(nums); Assert.Equal(expected, actual); }
[Fact] public void TestFindTheDuplicateBasicCase() { int[] nums = {1, 3, 4, 2, 2}; int expected = 2; int actual = Method_id_433.FindTheDuplicate(nums); Assert.Equal(expected, actual); }
[Fact] public void TestFindTheDuplicateAnotherBasicCase() { int[] nums = {3, 1, 3, 4, 2}; int expected = 3; int actual = Method_id_433.FindTheDuplicate(nums); Assert.Equal(expected, actual); }
[Fact] public void TestFindTheDuplicateWithDuplicateAtBeginning() { int[] nums = {2, 1, 3, 2}; int expected = 2; int actual = Method_id_433.FindTheDuplicate(nums); Assert.Equal(expected, actual); }
[Fact] public void TestFindTheDuplicateWithLongerChainBeforeCycle() { int[] nums = {1, 2, 3, 4, 5, 6, 7, 8, 9, 6}; int expected = 6; int actual = Method_id_433.FindTheDuplicate(nums); Assert.Equal(expected, actual); }

    }
}
