using Xunit;

namespace focal.Tests
{
    public class Method_id_354Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSortEmptyArray() { string[] array = new string[0]; string[] temp = new string[0]; Method_id_354.Sort(array, 0, -1, 0, temp); Assert.Empty(array); }
[Fact] public void TestSortSingleElementArray() { string[] array = new string[] { "apple" }; string[] expected = new string[] { "apple" }; string[] temp = new string[1]; Method_id_354.Sort(array, 0, 0, 0, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortArrayAlreadySorted() { string[] array = new string[] { "apple", "banana", "cherry", "date" }; string[] expected = new string[] { "apple", "banana", "cherry", "date" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortArrayReverseSorted() { string[] array = new string[] { "date", "cherry", "banana", "apple" }; string[] expected = new string[] { "apple", "banana", "cherry", "date" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortArrayWithDuplicates() { string[] array = new string[] { "banana", "apple", "banana", "cherry", "apple" }; string[] expected = new string[] { "apple", "apple", "banana", "banana", "cherry" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortArrayDifferentLengths() { string[] array = new string[] { "b", "aaa", "c", "bb" }; string[] expected = new string[] { "aaa", "b", "bb", "c" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortArrayWithEmptyStrings() { string[] array = new string[] { "b", "", "a", "" }; string[] expected = new string[] { "", "", "a", "b" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortSubArray() { string[] array = new string[] { "skip", "zebra", "apple", "orange", "skip" }; string[] expected = new string[] { "skip", "apple", "orange", "zebra", "skip" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 1, 3, 0, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortNullStringsThrowsNullReferenceException() { string[] arrayWithNulls = new string[] { "a", null, "b" }; string[] tempForNulls = new string[3]; Assert.Throws<NullReferenceException>(() => Method_id_354.Sort(arrayWithNulls, 0, 2, 0, tempForNulls)); }
[Fact] public void TestSortWithDifferentDepthD() { string[] array = new string[] { "cat", "cab", "car" }; string[] expected = new string[] { "cab", "car", "cat" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortArrayComplexStrings() { string[] array = new string[] { "abc", "abd", "aab", "aba", "az", "a" }; string[] expected = new string[] { "a", "aab", "aba", "abc", "abd", "az" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortShortStringsAtDepth() { string[] array = new string[] { "x", "y", "z" }; string[] expected = new string[] { "x", "y", "z" }; string[] temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 1, temp); Assert.Equal(expected, array); }
[Fact] public void TestSortStringsWithHighCodePointCharThrowsIndexOutOfRangeException() { string[] array = new string[] { "Ωapple", "Ωbanana" }; string[] temp = new string[array.Length]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_354.Sort(array, 0, array.Length - 1, 0, temp)); }

    }
}
