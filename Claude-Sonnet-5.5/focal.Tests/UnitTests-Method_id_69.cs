using Xunit;

namespace focal.Tests
{
    public class Method_id_69Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSimplePalindromeNoTrashReturnsTrue() { string input = "abba"; string trash = ""; bool result = Method_id_69.IsPalindromeWithTrashSymbols(input, trash); Assert.True(result); }
[Fact] public void TestNonPalindromeNoTrashReturnsFalse() { string input = "abc"; string trash = ""; bool result = Method_id_69.IsPalindromeWithTrashSymbols(input, trash); Assert.False(result); }
[Fact] public void TestPalindromeWithTrashInMiddleReturnsTrue() { string input = "a,b,a"; string trash = ","; bool result = Method_id_69.IsPalindromeWithTrashSymbols(input, trash); Assert.True(result); }
[Fact] public void TestCaseInsensitivePalindromeReturnsTrue() { string input = "AbBa"; string trash = ""; bool result = Method_id_69.IsPalindromeWithTrashSymbols(input, trash); Assert.True(result); }
[Fact] public void TestTrashSymbolsCaseInsensitiveReturnsTrue() { string input = "XaAX"; string trash = "x"; bool result = Method_id_69.IsPalindromeWithTrashSymbols(input, trash); Assert.True(result); }
[Fact] public void TestUppercaseTrashSymbolsMatchLowercaseInputReturnsTrue() { string input = "xaax"; string trash = "X"; bool result = Method_id_69.IsPalindromeWithTrashSymbols(input, trash); Assert.True(result); }
[Fact] public void TestEmptyInputReturnsTrue() { string input = ""; string trash = "!"; bool result = Method_id_69.IsPalindromeWithTrashSymbols(input, trash); Assert.True(result); }
[Fact] public void TestSingleCharacterReturnsTrue() { string input = "a"; string trash = ""; bool result = Method_id_69.IsPalindromeWithTrashSymbols(input, trash); Assert.True(result); }
[Fact] public void TestAllTrashSymbolsReturnsTrue() { string input = "!!!"; string trash = "!"; bool result = Method_id_69.IsPalindromeWithTrashSymbols(input, trash); Assert.True(result); }
[Fact] public void TestNonPalindromeWithTrashReturnsFalse() { string input = "a,b,c"; string trash = ","; bool result = Method_id_69.IsPalindromeWithTrashSymbols(input, trash); Assert.False(result); }
[Fact] public void TestTrashOnRightEndSkippedReturnsTrue() { string input = "aba!!"; string trash = "!"; bool result = Method_id_69.IsPalindromeWithTrashSymbols(input, trash); Assert.True(result); }
[Fact] public void TestTrashOnLeftEndSkippedReturnsTrue() { string input = "!!aba"; string trash = "!"; bool result = Method_id_69.IsPalindromeWithTrashSymbols(input, trash); Assert.True(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string trash = "!"; Assert.Throws<NullReferenceException>(() => Method_id_69.IsPalindromeWithTrashSymbols(null, trash)); }
[Fact] public void TestNullTrashSymbolsThrowsNullReferenceException() { string input = "abba"; Assert.Throws<NullReferenceException>(() => Method_id_69.IsPalindromeWithTrashSymbols(input, null)); }

    }
}
