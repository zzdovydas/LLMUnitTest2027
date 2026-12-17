using Xunit;

namespace focal.Tests
{
    public class Method_id_354Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestLeftEqualsRightDoesNotModifyArray() { var array = new string[] { "b", "a" }; var temp = new string[2]; Method_id_354.Sort(array, 1, 1, 0, temp); Assert.Equal(new string[] { "b", "a" }, array); }
[Fact] public void TestLeftGreaterThanRightDoesNotModifyArray() { var array = new string[] { "b", "a" }; var temp = new string[2]; Method_id_354.Sort(array, 1, 0, 0, temp); Assert.Equal(new string[] { "b", "a" }, array); }
[Fact] public void TestSortUnsortedWordsSortsAscending() { var array = new string[] { "banana", "apple", "cherry", "date" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(new string[] { "apple", "banana", "cherry", "date" }, array); }
[Fact] public void TestSortStringsWithCommonPrefixesAndEmptyString() { var array = new string[] { "abc", "ab", "a", "abcd", "" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(new string[] { "", "a", "ab", "abc", "abcd" }, array); }
[Fact] public void TestSortDuplicateStrings() { var array = new string[] { "aa", "b", "aa", "b", "a" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(new string[] { "a", "aa", "aa", "b", "b" }, array); }
[Fact] public void TestSortAlreadySortedArrayRemainsSorted() { var array = new string[] { "a", "b", "c" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(new string[] { "a", "b", "c" }, array); }
[Fact] public void TestSortSubRangeOnlySortsRange() { var array = new string[] { "d", "c", "b", "a" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 1, 2, 0, temp); Assert.Equal(new string[] { "d", "b", "c", "a" }, array); }
[Fact] public void TestSortWithNonZeroDepthSortsByCharacterAtDepth() { var array = new string[] { "xc", "xa", "xb" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 1, temp); Assert.Equal(new string[] { "xa", "xb", "xc" }, array); }
[Fact] public void TestSortAllEmptyStrings() { var array = new string[] { "", "", "" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(new string[] { "", "", "" }, array); }
[Fact] public void TestSortUppercaseAndLowercaseUsesOrdinalOrder() { var array = new string[] { "b", "B", "a", "A" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(new string[] { "A", "B", "a", "b" }, array); }
[Fact] public void TestSortCharacterAboveByteRangeThrowsIndexOutOfRangeException() { var array = new string[] { "a", new string((char)256, 1) }; var temp = new string[array.Length]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_354.Sort(array, 0, array.Length - 1, 0, temp)); }

    }
}
