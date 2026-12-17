using Xunit;

namespace focal.Tests
{
    public class Method_id_69Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringsReturnTrue() { string inputString = ""; string trashSymbolsString = ""; bool result = Method_id_69.IsPalindromeWithTrashSymbols(inputString, trashSymbolsString); Assert.True(result); }
[Fact] public void TestNormalPalindromeReturnsTrue() { string inputString = "racecar"; string trashSymbolsString = ""; bool result = Method_id_69.IsPalindromeWithTrashSymbols(inputString, trashSymbolsString); Assert.True(result); }
[Fact] public void TestNonPalindromeReturnsFalse() { string inputString = "hello"; string trashSymbolsString = ""; bool result = Method_id_69.IsPalindromeWithTrashSymbols(inputString, trashSymbolsString); Assert.False(result); }
[Fact] public void TestPalindromeWithTrashSymbolsReturnsTrue() { string inputString = "a@b!!b@a"; string trashSymbolsString = "@!"; bool result = Method_id_69.IsPalindromeWithTrashSymbols(inputString, trashSymbolsString); Assert.True(result); }
[Fact] public void TestNonPalindromeWithTrashSymbolsReturnsFalse() { string inputString = "a@b!!c@a"; string trashSymbolsString = "@!"; bool result = Method_id_69.IsPalindromeWithTrashSymbols(inputString, trashSymbolsString); Assert.False(result); }
[Fact] public void TestCaseInsensitivityReturnsTrue() { string inputString = "RaceCar"; string trashSymbolsString = ""; bool result = Method_id_69.IsPalindromeWithTrashSymbols(inputString, trashSymbolsString); Assert.True(result); }
[Fact] public void TestTrashSymbolsCaseInsensitivityReturnsTrue() { string inputString = "aBcdcBba"; string trashSymbolsString = "B"; bool result = Method_id_69.IsPalindromeWithTrashSymbols(inputString, trashSymbolsString); Assert.True(result); }
[Fact] public void TestOnlyTrashSymbolsReturnsTrue() { string inputString = "@@@"; string trashSymbolsString = "@"; bool result = Method_id_69.IsPalindromeWithTrashSymbols(inputString, trashSymbolsString); Assert.True(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string inputString = null; string trashSymbolsString = ""; Assert.Throws<NullReferenceException>(() => Method_id_69.IsPalindromeWithTrashSymbols(inputString, trashSymbolsString)); }
[Fact] public void TestNullTrashSymbolsThrowsNullReferenceException() { string inputString = "racecar"; string trashSymbolsString = null; Assert.Throws<NullReferenceException>(() => Method_id_69.IsPalindromeWithTrashSymbols(inputString, trashSymbolsString)); }

    }
}
