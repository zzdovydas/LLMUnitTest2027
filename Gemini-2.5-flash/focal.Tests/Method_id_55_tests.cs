using Xunit;

namespace focal.Tests
{
    public class Method_id_55Tests
    {
        // Generated tests will be inserted below.
        [Fact]public void TestEmptyStringReturnsTrueAndZeroLength(){string str = "";(bool isPalindrome, int originalLength) result = Method_id_55.IsPalindrome(str);Assert.True(result.isPalindrome);Assert.Equal(0, result.originalLength);}
[Fact]public void TestSingleCharacterStringReturnsTrueAndOriginalLength(){string str = "a";(bool isPalindrome, int originalLength) result = Method_id_55.IsPalindrome(str);Assert.True(result.isPalindrome);Assert.Equal(1, result.originalLength);}
[Fact]public void TestSingleWhitespaceCharacterStringReturnsTrueAndOriginalLength(){string str = " ";(bool isPalindrome, int originalLength) result = Method_id_55.IsPalindrome(str);Assert.True(result.isPalindrome);Assert.Equal(1, result.originalLength);}
[Fact]public void TestSimplePalindromeReturnsTrueAndOriginalLength(){string str = "madam";(bool isPalindrome, int originalLength) result = Method_id_55.IsPalindrome(str);Assert.True(result.isPalindrome);Assert.Equal(5, result.originalLength);}
[Fact]public void TestPalindromeWithMixedCaseReturnsTrueAndOriginalLength(){string str = "Madam";(bool isPalindrome, int originalLength) result = Method_id_55.IsPalindrome(str);Assert.True(result.isPalindrome);Assert.Equal(5, result.originalLength);}
[Fact]public void TestPalindromeWithSpacesReturnsTrueAndOriginalLength(){string str = "race car";(bool isPalindrome, int originalLength) result = Method_id_55.IsPalindrome(str);Assert.True(result.isPalindrome);Assert.Equal(8, result.originalLength);}
[Fact]public void TestPalindromeWithPunctuationReturnsTrueAndOriginalLength(){string str = "A man, a plan, a canal: Panama";(bool isPalindrome, int originalLength) result = Method_id_55.IsPalindrome(str);Assert.True(result.isPalindrome);Assert.Equal(30, result.originalLength);}
[Fact]public void TestPalindromeWithSpacesAndPunctuationReturnsTrueAndOriginalLength(){string str = "No lemon, no melon.";(bool isPalindrome, int originalLength) result = Method_id_55.IsPalindrome(str);Assert.True(result.isPalindrome);Assert.Equal(20, result.originalLength);}
[Fact]public void TestStringBecomesPalindromeAfterCleaningReturnsTrueAndOriginalLength(){string str = "A.B.A";(bool isPalindrome, int originalLength) result = Method_id_55.IsPalindrome(str);Assert.True(result.isPalindrome);Assert.Equal(5, result.originalLength);}
[Fact]public void TestStringOfOnlyNonAlphanumericCharactersReturnsTrueAndOriginalLength(){string str = ", . ! ";(bool isPalindrome, int originalLength) result = Method_id_55.IsPalindrome(str);Assert.True(result.isPalindrome);Assert.Equal(6, result.originalLength);}
[Fact]public void TestSimpleNonPalindromeReturnsFalseAndZeroLength(){string str = "hello";(bool isPalindrome, int originalLength) result = Method_id_55.IsPalindrome(str);Assert.False(result.isPalindrome);Assert.Equal(0, result.originalLength);}
[Fact]public void TestNonPalindromeWithMixedCaseReturnsFalseAndZeroLength(){string str = "Hello";(bool isPalindrome, int originalLength) result = Method_id_55.IsPalindrome(str);Assert.False(result.isPalindrome);Assert.Equal(0, result.originalLength);}
[Fact]public void TestNonPalindromeWithSpacesReturnsFalseAndZeroLength(){string str = "not a palindrome";(bool isPalindrome, int originalLength) result = Method_id_55.IsPalindrome(str);Assert.False(result.isPalindrome);Assert.Equal(0, result.originalLength);}
[Fact]public void TestNonPalindromeWithPunctuationReturnsFalseAndZeroLength(){string str = "Hello, World!";(bool isPalindrome, int originalLength) result = Method_id_55.IsPalindrome(str);Assert.False(result.isPalindrome);Assert.Equal(0, result.originalLength);}

    }
}
