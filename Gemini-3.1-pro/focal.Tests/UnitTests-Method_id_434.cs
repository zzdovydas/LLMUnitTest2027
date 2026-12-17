using Xunit;

namespace focal.Tests
{
    public class Method_id_434Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMajorityElementExistsReturnsMajorityElement() { int[] nums = new int[] { 2, 2, 1, 1, 1, 2, 2 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(2, result); }
[Fact] public void TestNoMajorityElementEvenLengthReturnsMinusOne() { int[] nums = new int[] { 1, 2, 3, 4 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(-1, result); }
[Fact] public void TestSingleElementReturnsElement() { int[] nums = new int[] { 5 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(5, result); }
[Fact] public void TestCounterHitsZeroThenRecoversReturnsElement() { int[] nums = new int[] { 1, 2, 3, 3 }; int result = Method_id_434.FindMajorityElement(nums); Assert.Equal(3, result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { int[] nums = null; Assert.Throws<NullReferenceException>(() => Method_id_434.FindMajorityElement(nums)); }
[Fact] public void TestEmptyInputThrowsIndexOutOfRangeException() { int[] nums = new int[0]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_434.FindMajorityElement(nums)); }

    }
}
