using Xunit;

namespace focal.Tests
{
    public class Method_id_299Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputReturnsEmptyString() { string input = null; string result = Method_id_299.GetFirstLetterCapitalOp(input); Assert.Equal(string.Empty, result); }
[Fact] public void TestEmptyInputReturnsEmptyString() { string input = ""; string result = Method_id_299.GetFirstLetterCapitalOp(input); Assert.Equal(string.Empty, result); }
[Fact] public void TestSingleWordReturnsFirstLetterCapitalized() { string input = "hello"; string result = Method_id_299.GetFirstLetterCapitalOp(input); Assert.Equal("H", result); }
[Fact] public void TestMultipleWordsReturnsFirstLettersCapitalized() { string input = "hello world"; string result = Method_id_299.GetFirstLetterCapitalOp(input); Assert.Equal("H W", result); }

    }
}
