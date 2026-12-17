using Xunit;

namespace focal.Tests
{
    public class Method_id_299Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputReturnsEmptyString() { string input = null; string result = Method_id_299.GetFirstLetterCapitalOp(input); Assert.Equal(string.Empty, result); }
[Fact] public void TestEmptyInputReturnsEmptyString() { string input = string.Empty; string result = Method_id_299.GetFirstLetterCapitalOp(input); Assert.Equal(string.Empty, result); }
[Fact] public void TestSingleWordReturnsCapitalFirstLetter() { string input = "hello"; string result = Method_id_299.GetFirstLetterCapitalOp(input); Assert.Equal("H", result); }
[Fact] public void TestMultipleWordsReturnsCapitalFirstLettersSeparatedBySpace() { string input = "hello big world"; string result = Method_id_299.GetFirstLetterCapitalOp(input); Assert.Equal("H B W", result); }
[Fact] public void TestAlreadyCapitalWordsReturnsSameLetters() { string input = "Alpha Beta"; string result = Method_id_299.GetFirstLetterCapitalOp(input); Assert.Equal("A B", result); }
[Fact] public void TestDoubleSpaceThrowsArgumentOutOfRangeException() { string input = "a  b"; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_299.GetFirstLetterCapitalOp(input)); }
[Fact] public void TestLeadingSpaceThrowsArgumentOutOfRangeException() { string input = " a"; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_299.GetFirstLetterCapitalOp(input)); }
[Fact] public void TestWhitespaceOnlyInputThrowsArgumentOutOfRangeException() { string input = " "; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_299.GetFirstLetterCapitalOp(input)); }

    }
}
