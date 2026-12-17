using Xunit;

namespace focal.Tests
{
    public class Method_id_61Tests
    {
        // Generated tests will be inserted below.
        [Fact]public void TestEmptyStringReturnsTrue(){string value = "";bool result = Method_id_61.IsPalindrome(value);Assert.True(result);}
[Fact]public void TestSingleCharacterStringReturnsTrue(){string value = "a";bool result = Method_id_61.IsPalindrome(value);Assert.True(result);}
[Fact]public void TestEvenLengthPalindromeReturnsTrue(){string value = "abba";bool result = Method_id_61.IsPalindrome(value);Assert.True(result);}
[Fact]public void TestOddLengthPalindromeReturnsTrue(){string value = "racecar";bool result = Method_id_61.IsPalindrome(value);Assert.True(result);}
[Fact]public void TestMixedCasePalindromeReturnsTrue(){string value = "Racecar";bool result = Method_id_61.IsPalindrome(value);Assert.True(result);}
[Fact]public void TestNonPalindromeFirstLastMismatchReturnsFalse(){string value = "abc";bool result = Method_id_61.IsPalindrome(value);Assert.False(result);}
[Fact]public void TestNonPalindromeMiddleMismatchEvenLengthReturnsFalse(){string value = "abca";bool result = Method_id_61.IsPalindrome(value);Assert.False(result);}
[Fact]public void TestNonPalindromeMiddleMismatchOddLengthReturnsFalse(){string value = "abxaba";bool result = Method_id_61.IsPalindrome(value);Assert.False(result);}

    }
}
