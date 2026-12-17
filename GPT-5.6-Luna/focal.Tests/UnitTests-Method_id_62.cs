using Xunit;

namespace focal.Tests
{
    public class Method_id_62Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestPhraseWithPunctuationAndSpacesReturnsTrue() { string sentence = "A man, a plan, a canal: Panama"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] void TestMixedCaseLettersReturnTrue() { string sentence = "RaceCar"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] void TestNonPalindromeLettersReturnsFalse() { string sentence = "Hello"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.False(result); }
[Fact] void TestLettersWithDigitsAndPunctuationReturnFalseWhenFilteredTextIsNotPalindrome() { string sentence = "a1b"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.False(result); }
[Fact] void TestOnlyNonlettersReturnsTrue() { string sentence = "12345 !?.,\t"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] void TestEmptySentenceReturnsTrue() { string sentence = string.Empty; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] void TestSingleLetterReturnsTrue() { string sentence = "Z"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] void TestAccentedLettersAreRecognizedAsLetters() { string sentence = "Été"; bool result = Method_id_62.IsSentencePalindrome(sentence); Assert.True(result); }
[Fact] void TestNullSentenceThrowsNullReferenceException() { string sentence = null!; Assert.Throws<System.NullReferenceException>(() => Method_id_62.IsSentencePalindrome(sentence)); }

    }
}
