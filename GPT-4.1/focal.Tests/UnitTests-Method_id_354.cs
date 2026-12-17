using Xunit;

namespace focal.Tests
{
    public class Method_id_354Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortSingleElementArrayNoOp() { string[] array = { "abc" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, 0, 0, temp); Assert.Equal(new[] { "abc" }, array); }
[Fact] public void TestSortAlreadySorted() { string[] array = { "a", "b", "c" }; string[] expected = { "a", "b", "c" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, 2, 0, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortReverseOrder() { string[] array = { "c", "b", "a" }; string[] expected = { "a", "b", "c" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, 2, 0, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortStringsDifferentLengths() { string[] array = { "banana", "ban", "band" }; string[] expected = { "ban", "banana", "band" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, 2, 0, temp); Array.Sort(expected); Assert.Equal(expected, array); }
[Fact] public void TestSortWithEmptyStrings() { string[] array = { "", "a", "ab", "" }; string[] expected = { "", "", "a", "ab" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, 3, 0, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortSubArray() { string[] array = { "z", "y", "x", "w" }; string[] expected = { "z", "w", "x", "y" }; string[] temp = new string[2]; Method_id_354.Sort(array, 1, 2, 0, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortAllEmptyStrings() { string[] array = { "", "", "" }; string[] expected = { "", "", "" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, 2, 0, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortSingleEmptyString() { string[] array = { "" }; string[] expected = { "" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, 0, 0, temp); Assert.Equal(expected, array); }

    }
}
