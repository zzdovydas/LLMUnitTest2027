using Xunit;

namespace focal.Tests
{
    public class Method_id_495Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SectionSortedDescendingReturnsTrueForDescendingArray() { var obj = new Method_id_495(); int[] array = {5, 4, 3, 2, 1}; bool result = obj.SectionSortedDescending(array, 0, 4); Assert.True(result); }
[Fact] public void SectionSortedDescendingReturnsFalseForNonDescendingArray() { var obj = new Method_id_495(); int[] array = {5, 4, 6, 2, 1}; bool result = obj.SectionSortedDescending(array, 0, 4); Assert.False(result); }
[Fact] public void SectionSortedDescendingSingleElementReturnsTrue() { var obj = new Method_id_495(); int[] array = {42}; bool result = obj.SectionSortedDescending(array, 0, 0); Assert.True(result); }
[Fact] public void SectionSortedDescendingEqualElementsReturnsTrue() { var obj = new Method_id_495(); int[] array = {7, 7, 7, 7, 7}; bool result = obj.SectionSortedDescending(array, 0, 4); Assert.True(result); }
[Fact] public void SectionSortedDescendingWorksOnSectionOfArray() { var obj = new Method_id_495(); int[] array = {9, 7, 5, 3, 4}; bool result = obj.SectionSortedDescending(array, 1, 3); Assert.True(result); }
[Fact] public void SectionSortedDescendingSectionIsNotDescendingReturnsFalse() { var obj = new Method_id_495(); int[] array = {9, 7, 6, 8, 5}; bool result = obj.SectionSortedDescending(array, 1, 3); Assert.False(result); }

    }
}
