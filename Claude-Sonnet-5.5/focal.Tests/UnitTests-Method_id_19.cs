using Xunit;

namespace focal.Tests
{
    public class Method_id_19Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyString() { var sorter = new Method_id_19(); var input = ""; var result = sorter.Sort(input); Assert.Equal("", result); }
[Fact] public void TestSingleCharacterReturnsSame() { var sorter = new Method_id_19(); var input = "a"; var result = sorter.Sort(input); Assert.Equal("a", result); }
[Fact] public void TestAlreadySortedStringReturnsSame() { var sorter = new Method_id_19(); var input = "abcde"; var result = sorter.Sort(input); Assert.Equal("abcde", result); }
[Fact] public void TestReverseSortedStringReturnsSorted() { var sorter = new Method_id_19(); var input = "edcba"; var result = sorter.Sort(input); Assert.Equal("abcde", result); }
[Fact] public void TestUnsortedStringReturnsSorted() { var sorter = new Method_id_19(); var input = "hello"; var result = sorter.Sort(input); Assert.Equal("ehllo", result); }
[Fact] public void TestDuplicateCharactersReturnsSorted() { var sorter = new Method_id_19(); var input = "banana"; var result = sorter.Sort(input); Assert.Equal("aaabnn", result); }
[Fact] public void TestMixedCaseAndDigitsSortedByCharCode() { var sorter = new Method_id_19(); var input = "bA1a"; var result = sorter.Sort(input); Assert.Equal("1Aab", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { var sorter = new Method_id_19(); Assert.Throws<NullReferenceException>(() => sorter.Sort(null)); }

    }
}
