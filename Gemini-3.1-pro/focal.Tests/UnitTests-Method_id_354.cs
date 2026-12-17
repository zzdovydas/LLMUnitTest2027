using Xunit;

namespace focal.Tests
{
    public class Method_id_354Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SortEmptyArrayReturnsImmediately() { string[] array = new string[0]; string[] temp = new string[0]; Method_id_354.Sort(array, 0, -1, 0, temp); Assert.Empty(array); }
[Fact] public void SortSingleElementReturnsImmediately() { string[] array = new string[] { "a" }; string[] temp = new string[1]; Method_id_354.Sort(array, 0, 0, 0, temp); Assert.Equal("a", array[0]); }
[Fact] public void SortMultipleStringsCorrectlySorts() { string[] array = new string[] { "banana", "apple", "cherry" }; string[] temp = new string[3]; Method_id_354.Sort(array, 0, 2, 0, temp); Assert.Equal(new string[] { "apple", "banana", "cherry" }, array); }
[Fact] public void SortStringsWithDifferentLengthsCorrectlySorts() { string[] array = new string[] { "a", "ab", "", "b", "abc" }; string[] temp = new string[5]; Method_id_354.Sort(array, 0, 4, 0, temp); Assert.Equal(new string[] { "", "a", "ab", "abc", "b" }, array); }
[Fact] public void SortStringsWithDuplicatesCorrectlySorts() { string[] array = new string[] { "b", "a", "b", "a" }; string[] temp = new string[4]; Method_id_354.Sort(array, 0, 3, 0, temp); Assert.Equal(new string[] { "a", "a", "b", "b" }, array); }

    }
}
