using Xunit;

namespace focal.Tests
{
    public class Method_id_354Tests
    {
        // Generated tests will be inserted below.
        [Fact] void SortEmptyRangeLeavesArrayUnchanged() { var array = new string[0]; var temp = new string[0]; Method_id_354.Sort(array, 0, -1, 0, temp); Assert.Empty(array); }
[Fact] void SortSingleElementRangeLeavesArrayUnchanged() { var array = new[] { "left", "unchanged", "right" }; Method_id_354.Sort(array, 1, 1, 0, null); Assert.Equal(new[] { "left", "unchanged", "right" }, array); }
[Fact] void SortsStringsWithPrefixesEmptyValuesAndDuplicates() { var array = new[] { "banana", "apple", "app", "", "apricot", "banana", "a" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(new[] { "", "a", "app", "apple", "apricot", "banana", "banana" }, array); }
[Fact] void SortsOnlyTheRequestedSubrange() { var array = new[] { "keepLeft", "dog", "cat", "", "keepRight" }; var temp = new string[3]; Method_id_354.Sort(array, 1, 3, 0, temp); Assert.Equal(new[] { "keepLeft", "", "cat", "dog", "keepRight" }, array); }
[Fact] void SortsValuesStartingAtANonzeroDepth() { var array = new[] { "x9", "x1", "x10", "x0", "x" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 1, temp); Assert.Equal(new[] { "x", "x0", "x1", "x10", "x9" }, array); }
[Fact] void SortsCharactersAtTheSupportedByteBoundaries() { var array = new[] { "\u00FF", "\u0000", "\u0001", "\u00FE", "\u0080" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 0, temp); Assert.Equal(new[] { "\u0000", "\u0001", "\u0080", "\u00FE", "\u00FF" }, array); }
[Fact] void SortAtDepthPastAllStringLengthsPreservesStableOrder() { var array = new[] { "z", "a", "m" }; var temp = new string[array.Length]; Method_id_354.Sort(array, 0, array.Length - 1, 1, temp); Assert.Equal(new[] { "z", "a", "m" }, array); }
[Fact] void SortThrowsForCharacterOutsideSupportedRange() { var array = new[] { "\u0100", "a" }; var temp = new string[array.Length]; Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_354.Sort(array, 0, array.Length - 1, 0, temp)); }
[Fact] void SortThrowsForNullArrayWithNonemptyRange() { var temp = new string[2]; Assert.Throws<System.NullReferenceException>(() => Method_id_354.Sort(null, 0, 1, 0, temp)); }

    }
}
