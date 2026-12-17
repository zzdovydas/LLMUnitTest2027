using Xunit;

namespace focal.Tests
{
    public class Method_id_495Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDescendingSectionReturnsTrue() { var instance = new Method_id_495(); var array = new int[] { 5, 4, 3, 2, 1 }; var result = instance.SectionSortedDescending(array, 0, 4); Assert.True(result); }
[Fact] public void TestAscendingPairReturnsFalse() { var instance = new Method_id_495(); var array = new int[] { 1, 2, 3, 4, 5 }; var result = instance.SectionSortedDescending(array, 0, 4); Assert.False(result); }
[Fact] public void TestEndingEqualsBeginningReturnsTrue() { var instance = new Method_id_495(); var array = new int[] { 1, 2, 3 }; var result = instance.SectionSortedDescending(array, 1, 1); Assert.True(result); }
[Fact] public void TestEndingLessThanBeginningReturnsTrue() { var instance = new Method_id_495(); var array = new int[] { 1, 2, 3 }; var result = instance.SectionSortedDescending(array, 2, 0); Assert.True(result); }
[Fact] public void TestEqualElementsReturnsTrue() { var instance = new Method_id_495(); var array = new int[] { 3, 3, 3, 3 }; var result = instance.SectionSortedDescending(array, 0, 3); Assert.True(result); }
[Fact] public void TestAscendingOutsideSubrangeReturnsTrue() { var instance = new Method_id_495(); var array = new int[] { 1, 2, 9, 8, 7, 10 }; var result = instance.SectionSortedDescending(array, 2, 4); Assert.True(result); }
[Fact] public void TestAscendingAtBeginningOfSubrangeReturnsFalse() { var instance = new Method_id_495(); var array = new int[] { 5, 1, 2, 0 }; var result = instance.SectionSortedDescending(array, 0, 3); Assert.False(result); }
[Fact] public void TestAscendingAtEndOfSubrangeReturnsFalse() { var instance = new Method_id_495(); var array = new int[] { 5, 4, 3, 6 }; var result = instance.SectionSortedDescending(array, 0, 3); Assert.False(result); }

    }
}
