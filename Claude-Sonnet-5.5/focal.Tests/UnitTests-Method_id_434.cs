using Xunit;

namespace focal.Tests
{
    public class Method_id_434Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleElementReturnsElement() { int[] nums = new int[] { 5 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(5, result); }
[Fact] public void TestMajorityAtStartReturnsMajority() { int[] nums = new int[] { 3, 3, 4 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(3, result); }
[Fact] public void TestTwoDifferentElementsReturnsMinusOne() { int[] nums = new int[] { 1, 2 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(-1, result); }
[Fact] public void TestCounterResetsToZeroAndCandidateChanges() { int[] nums = new int[] { 2, 2, 1, 1, 1, 2, 2 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(2, result); }
[Fact] public void TestAlternatingElementsReturnsMinusOne() { int[] nums = new int[] { 1, 2, 1, 2 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(-1, result); }
[Fact] public void TestCandidateReplacedAfterZeroCounter() { int[] nums = new int[] { 1, 2, 3 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(3, result); }
[Fact] public void TestNegativeNumbersMajority() { int[] nums = new int[] { -1, -1, -1, 2 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(-1, result); }
[Fact] public void TestAllSameElementsReturnsElement() { int[] nums = new int[] { 7, 7, 7, 7 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(7, result); }
[Fact] public void TestEmptyArrayThrowsIndexOutOfRangeException() { int[] nums = new int[0]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_434.FindMajorityElement(nums)); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_434.FindMajorityElement(null)); }

    }
}
