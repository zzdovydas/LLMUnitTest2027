using Xunit;

namespace focal.Tests
{
    public class Method_id_495Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSectionSortedDescendingReturnsTrueWhenSorted() { var instance = new Method_id_495(); int[] array = new int[] { 5, 4, 3, 2, 1 }; bool result = instance.SectionSortedDescending(array, 1, 3); Assert.True(result); }
[Fact] public void TestSectionSortedDescendingReturnsFalseWhenNotSorted() { var instance = new Method_id_495(); int[] array = new int[] { 5, 2, 3, 4, 1 }; bool result = instance.SectionSortedDescending(array, 1, 3); Assert.False(result); }
[Fact] public void TestSectionSortedDescendingReturnsTrueForSingleElement() { var instance = new Method_id_495(); int[] array = new int[] { 1, 2, 3 }; bool result = instance.SectionSortedDescending(array, 1, 1); Assert.True(result); }
[Fact] public void TestSectionSortedDescendingWithDuplicatesReturnsTrue() { var instance = new Method_id_495(); int[] array = new int[] { 5, 4, 4, 2, 1 }; bool result = instance.SectionSortedDescending(array, 1, 3); Assert.True(result); }
[Fact] public void TestSectionSortedDescendingThrowsIndexOutOfRangeExceptionWhenEndingIsOutOfBounds() { var instance = new Method_id_495(); int[] array = new int[] { 5, 4, 3, 2, 1 }; Assert.Throws<IndexOutOfRangeException>(() => instance.SectionSortedDescending(array, 1, 5)); }
[Fact] public void TestSectionSortedDescendingThrowsNullReferenceExceptionForNullArray() { var instance = new Method_id_495(); Assert.Throws<NullReferenceException>(() => instance.SectionSortedDescending(null, 0, 1)); }

    }
}
