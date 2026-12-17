using Xunit;

namespace focal.Tests
{
    public class Method_id_457Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ReverseWordsReturnsWordsInReverseOrder() { var method = new Method_id_457(); string input = "the sky is blue"; string expected = "blue is sky the "; string actual = method.ReverseWords(input); Assert.Equal(expected, actual); }
[Fact] public void ReverseWordsReturnsTrailingSpaceForEmptyInput() { var method = new Method_id_457(); string input = ""; string expected = " "; string actual = method.ReverseWords(input); Assert.Equal(expected, actual); }
[Fact] public void ReverseWordsReturnsTrailingSpaceForSingleWord() { var method = new Method_id_457(); string input = "hello"; string expected = "hello "; string actual = method.ReverseWords(input); Assert.Equal(expected, actual); }
[Fact] public void ReverseWordsPreservesRepeatedSpaces() { var method = new Method_id_457(); string input = "hello  world"; string expected = "world  hello "; string actual = method.ReverseWords(input); Assert.Equal(expected, actual); }
[Fact] public void ReverseWordsPreservesLeadingAndTrailingSpaces() { var method = new Method_id_457(); string input = "  hello world  "; string expected = "  world hello  "; string actual = method.ReverseWords(input); Assert.Equal(expected, actual); }
[Fact] public void ReverseWordsThrowsNullReferenceExceptionForNullInput() { var method = new Method_id_457(); string input = null; NullReferenceException exception = Assert.Throws<NullReferenceException>(() => method.ReverseWords(input)); Assert.NotNull(exception); }

    }
}
