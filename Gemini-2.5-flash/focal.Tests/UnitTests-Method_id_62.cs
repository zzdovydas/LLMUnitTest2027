using Xunit;

namespace focal.Tests
{
    public class Method_id_62Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullSentenceThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_62.IsSentencePalindrome(null)); }
[Fact] public void TestEmptySentenceReturnsTrue() { string sentence = String.Empty; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] public void TestSingleLetterSentenceReturnsTrue() { string sentence = "a"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] public void TestSingleNonLetterSentenceReturnsTrue() { string sentence = " "; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] public void TestSentenceOnlyNonLettersReturnsTrue() { string sentence = "!@#123$%^"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] public void TestSimplePalindromeReturnsTrue() { string sentence = "madam"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] public void TestSimpleNonPalindromeReturnsFalse() { string sentence = "hello"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.False(result); }
[Fact] public void TestComplexPalindromeReturnsTrue() { string sentence = "A man, a plan, a canal: Panama."; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] public void TestMixedCasePalindromeReturnsTrue() { string sentence = "Racecar"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] public void TestSentenceWithLeadingTrailingNonLettersReturnsTrue() { string sentence = " !Madam! "; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] public void TestSentenceWithNumbersAndPunctuationReturnsFalse() { string sentence = "1abc2"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.False(result); }
[Fact] public void TestPalindromeWithAllNonLettersBetweenReturnsTrue() { string sentence = "a!@b#c$c%b^a"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }

    }
}
