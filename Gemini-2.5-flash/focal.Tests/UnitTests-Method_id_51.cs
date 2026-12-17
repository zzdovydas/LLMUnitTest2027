using Xunit;

namespace focal.Tests
{
    public class Method_id_51Tests
    {
        // Generated tests will be inserted below.
        [Fact]public void TestNullStringThrowsNullReferenceException(){Assert.Throws<NullReferenceException>(() => Method_id_51.IsPalindrome(null));}
[Fact]public void TestEmptyStringReturnsTrue(){string str = "";bool result = Method_id_51.IsPalindrome(str);Assert.True(result);}
[Fact]public void TestSingleCharacterStringReturnsTrue(){string str = "a";bool result = Method_id_51.IsPalindrome(str);Assert.True(result);}
[Fact]public void TestSimplePalindromeEvenLengthReturnsTrue(){string str = "noon";bool result = Method_id_51.IsPalindrome(str);Assert.True(result);}
[Fact]public void TestSimplePalindromeOddLengthReturnsTrue(){string str = "madam";bool result = Method_id_51.IsPalindrome(str);Assert.True(result);}
[Fact]public void TestNonPalindromeReturnsFalse(){string str = "hello";bool result = Method_id_51.IsPalindrome(str);Assert.False(result);}
[Fact]public void TestPalindromeWithSpacesReturnsTrue(){string str = "taco cat";bool result = Method_id_51.IsPalindrome(str);Assert.True(result);}
[Fact]public void TestPalindromeWithMixedCaseReturnsTrue(){string str = "Level";bool result = Method_id_51.IsPalindrome(str);Assert.True(result);}
[Fact]public void TestComplexPalindromeWithSpacesAndMixedCaseReturnsTrue(){string str = "A man a plan a canal Panama";bool result = Method_id_51.IsPalindrome(str);Assert.True(result);}
[Fact]public void TestNonPalindromeWithSpacesReturnsFalse(){string str = "hello world";bool result = Method_id_51.IsPalindrome(str);Assert.False(result);}
[Fact]public void TestNonPalindromeWithMixedCaseReturnsFalse(){string str = "Hello World";bool result = Method_id_51.IsPalindrome(str);Assert.False(result);}
[Fact]public void TestStringWithOnlySpacesReturnsTrue(){string str = "   ";bool result = Method_id_51.IsPalindrome(str);Assert.True(result);}
[Fact]public void TestLongPalindromeReturnsTrue(){string str = "Was it a car or a cat I saw";bool result = Method_id_51.IsPalindrome(str);Assert.True(result);}
[Fact]public void TestLongNonPalindromeReturnsFalse(){string str = "This is not a palindrome";bool result = Method_id_51.IsPalindrome(str);Assert.False(result);}

    }
}
