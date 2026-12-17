using Xunit;

namespace focal.Tests
{
    public class Method_id_434Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleElementReturnsElement() { int[] nums = new int[] { 7 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(7, result); }
[Fact] public void TestMajorityExistsReturnsMajorityElement() { int[] nums = new int[] { 2, 2, 1, 2, 3, 2, 2 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(2, result); }
[Fact] public void TestNoMajorityReturnsCandidateElementBecauseCounterIsPositive() { int[] nums = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_434.FindMajorityElement(nums); Assert.InRange(result, 1, 5); }
[Fact] public void TestAllElementsDifferentOddLengthReturnsCandidateBecauseCounterIsOne() { int[] nums = new int[] { 1, 2, 3 }; int result = Method_id_434.FindMajorityElement(nums); Assert.True(result == 1 || result == 2 || result == 3); }
[Fact] public void TestCounterNeverZeroCandidateRemainsFirstElement() { int[] nums = new int[] { 10, 10, 10, 10 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(10, result); }

    }
}
