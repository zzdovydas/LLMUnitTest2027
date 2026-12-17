using Xunit;

namespace focal.Tests
{
    public class Method_id_495Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SectionSortedDescendingEmptySectionReturnsTrue() { Method_id_495 instance = new Method_id_495(); int[] array = {1, 2, 3}; int beginning = 1; int ending = 1; bool result = instance.SectionSortedDescending(array, beginning, ending); Assert.True(result); }
[Fact] public void SectionSortedDescendingSingleElementSectionReturnsTrue() { Method_id_495 instance = new Method_id_495(); int[] array = {5}; int beginning = 0; int ending = 0; bool result = instance.SectionSortedDescending(array, beginning, ending); Assert.True(result); }
[Fact] public void SectionSortedDescendingTwoElementsSortedDescendingReturnsTrue() { Method_id_495 instance = new Method_id_495(); int[] array = {5, 1}; int beginning = 0; int ending = 1; bool result = instance.SectionSortedDescending(array, beginning, ending); Assert.True(result); }
[Fact] public void SectionSortedDescendingTwoElementsNotSortedDescendingReturnsFalse() { Method_id_495 instance = new Method_id_495(); int[] array = {1, 5}; int beginning = 0; int ending = 1; bool result = instance.SectionSortedDescending(array, beginning, ending); Assert.False(result); }
[Fact] public void SectionSortedDescendingMultipleElementsFullySortedDescendingReturnsTrue() { Method_id_495 instance = new Method_id_495(); int[] array = {5, 4, 3, 2, 1}; int beginning = 0; int ending = 4; bool result = instance.SectionSortedDescending(array, beginning, ending); Assert.True(result); }
[Fact] public void SectionSortedDescendingMultipleElementsWithDuplicatesSortedDescendingReturnsTrue() { Method_id_495 instance = new Method_id_495(); int[] array = {5, 5, 4, 3, 3, 1}; int beginning = 0; int ending = 5; bool result = instance.SectionSortedDescending(array, beginning, ending); Assert.True(result); }
[Fact] public void SectionSortedDescendingFirstPairViolatesOrderReturnsFalse() { Method_id_495 instance = new Method_id_495(); int[] array = {1, 5, 4, 3, 2}; int beginning = 0; int ending = 4; bool result = instance.SectionSortedDescending(array, beginning, ending); Assert.False(result); }
[Fact] public void SectionSortedDescendingMiddlePairViolatesOrderReturnsFalse() { Method_id_495 instance = new Method_id_495(); int[] array = {5, 4, 2, 3, 1}; int beginning = 0; int ending = 4; bool result = instance.SectionSortedDescending(array, beginning, ending); Assert.False(result); }
[Fact] public void SectionSortedDescendingLastPairViolatesOrderReturnsFalse() { Method_id_495 instance = new Method_id_495(); int[] array = {5, 4, 3, 1, 2}; int beginning = 0; int ending = 4; bool result = instance.SectionSortedDescending(array, beginning, ending); Assert.False(result); }
[Fact] public void SectionSortedDescendingNegativeNumbersSortedDescendingReturnsTrue() { Method_id_495 instance = new Method_id_495(); int[] array = {1, 0, -1, -5}; int beginning = 0; int ending = 3; bool result = instance.SectionSortedDescending(array, beginning, ending); Assert.True(result); }
[Fact] public void SectionSortedDescendingNegativeNumbersNotSortedDescendingReturnsFalse() { Method_id_495 instance = new Method_id_495(); int[] array = {1, -5, -1, -10}; int beginning = 0; int ending = 3; bool result = instance.SectionSortedDescending(array, beginning, ending); Assert.False(result); }

    }
}
