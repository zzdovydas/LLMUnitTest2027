using Xunit;

namespace focal.Tests
{
    public class Method_id_495Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestArraySortedDescendingReturnsTrue() { var instance = new Method_id_495(); int[] array = new int[] { 5, 4, 3, 2, 1 }; bool result = instance.SectionSortedDescending(array, 0, 4); Assert.True(result); }
[Fact] internal void TestArraySortedAscendingReturnsFalse() { var instance = new Method_id_495(); int[] array = new int[] { 1, 2, 3, 4, 5 }; bool result = instance.SectionSortedDescending(array, 0, 4); Assert.False(result); }
[Fact] internal void TestArrayWithEqualElementsReturnsTrue() { var instance = new Method_id_495(); int[] array = new int[] { 3, 3, 3, 3, 3 }; bool result = instance.SectionSortedDescending(array, 0, 4); Assert.True(result); }
[Fact] internal void TestArrayPartiallyDescendingReturnsFalse() { var instance = new Method_id_495(); int[] array = new int[] { 5, 4, 3, 4, 2 }; bool result = instance.SectionSortedDescending(array, 0, 4); Assert.False(result); }
[Fact] internal void TestSingleElementSectionReturnsTrue() { var instance = new Method_id_495(); int[] array = new int[] { 1, 2, 3, 4, 5 }; bool result = instance.SectionSortedDescending(array, 2, 2); Assert.True(result); }
[Fact] internal void TestSubsectionDescendingReturnsTrue() { var instance = new Method_id_495(); int[] array = new int[] { 1, 9, 8, 7, 6, 2 }; bool result = instance.SectionSortedDescending(array, 1, 4); Assert.True(result); }
[Fact] internal void TestSubsectionNotDescendingReturnsFalse() { var instance = new Method_id_495(); int[] array = new int[] { 1, 6, 7, 8, 9, 2 }; bool result = instance.SectionSortedDescending(array, 1, 4); Assert.False(result); }
[Fact] internal void TestTwoElementDescendingReturnsTrue() { var instance = new Method_id_495(); int[] array = new int[] { 5, 3 }; bool result = instance.SectionSortedDescending(array, 0, 1); Assert.True(result); }
[Fact] internal void TestTwoElementAscendingReturnsFalse() { var instance = new Method_id_495(); int[] array = new int[] { 3, 5 }; bool result = instance.SectionSortedDescending(array, 0, 1); Assert.False(result); }
[Fact] internal void TestTwoElementEqualReturnsTrue() { var instance = new Method_id_495(); int[] array = new int[] { 5, 5 }; bool result = instance.SectionSortedDescending(array, 0, 1); Assert.True(result); }
[Fact] internal void TestMixedDescendingWithEqualsReturnsTrue() { var instance = new Method_id_495(); int[] array = new int[] { 10, 8, 8, 5, 3 }; bool result = instance.SectionSortedDescending(array, 0, 4); Assert.True(result); }
[Fact] internal void TestDescendingThenAscendingReturnsFalse() { var instance = new Method_id_495(); int[] array = new int[] { 10, 8, 6, 7, 5 }; bool result = instance.SectionSortedDescending(array, 0, 4); Assert.False(result); }

    }
}
