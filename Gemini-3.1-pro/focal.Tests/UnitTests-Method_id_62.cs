using Xunit;

namespace focal.Tests
{
    public class Method_id_62Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { string sentence = string.Empty; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] public void TestNullStringThrowsNullReferenceException() { string sentence = null; Assert.Throws<NullReferenceException>(() => Method_id_62.IsSentencePalindrome(sentence)); }
[Fact] public void TestPalindromeSentenceReturnsTrue() { string sentence = "A man, a plan, a canal: Panama"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] public void TestNonPalindromeSentenceReturnsFalse() { string sentence = "Hello World"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.False(result); }
[Fact] public void TestSentenceWithNumbersAndPunctuationReturnsTrue() { string sentence = "123a321"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] public void TestStringWithNoLettersReturnsTrue() { string sentence = "123456 !!!"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }

    }
}
