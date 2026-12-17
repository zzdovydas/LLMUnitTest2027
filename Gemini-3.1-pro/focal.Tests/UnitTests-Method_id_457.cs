using Xunit;

namespace focal.Tests
{
    public class Method_id_457Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestReverseWordsWithMultipleWords() { var instance = new Method_id_457(); string input = "hello world"; string expected = "world hello "; string actual = instance.ReverseWords(input); Assert.Equal(expected, actual); }
[Fact] public void TestReverseWordsWithSingleWord() { var instance = new Method_id_457(); string input = "hello"; string expected = "hello "; string actual = instance.ReverseWords(input); Assert.Equal(expected, actual); }
[Fact] public void TestReverseWordsWithEmptyString() { var instance = new Method_id_457(); string input = ""; string expected = " "; string actual = instance.ReverseWords(input); Assert.Equal(expected, actual); }
[Fact] public void TestReverseWordsWithNullStringThrowsNullReferenceException() { var instance = new Method_id_457(); Assert.Throws<NullReferenceException>(() => instance.ReverseWords(null)); }

    }
}
