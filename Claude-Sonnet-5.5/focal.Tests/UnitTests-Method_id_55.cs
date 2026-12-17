using Xunit;

namespace focal.Tests
{
    public class Method_id_55Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrueAndZero() { var method = typeof(Method_id_55).GetMethod("IsPalindrome", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var result = ((bool, int))method.Invoke(null, new object[] { "" }); Assert.True(result.Item1); Assert.Equal(0, result.Item2); }
[Fact] public void TestSingleCharacterReturnsTrueAndOne() { var method = typeof(Method_id_55).GetMethod("IsPalindrome", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var result = ((bool, int))method.Invoke(null, new object[] { "a" }); Assert.True(result.Item1); Assert.Equal(1, result.Item2); }
[Fact] public void TestMixedCasePalindromeReturnsTrueAndLength() { var method = typeof(Method_id_55).GetMethod("IsPalindrome", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var result = ((bool, int))method.Invoke(null, new object[] { "Racecar" }); Assert.True(result.Item1); Assert.Equal(7, result.Item2); }
[Fact] public void TestPalindromeWithSpacesAndPunctuationReturnsTrueAndLength() { var method = typeof(Method_id_55).GetMethod("IsPalindrome", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var result = ((bool, int))method.Invoke(null, new object[] { "A man, a plan, a canal: Panama" }); Assert.True(result.Item1); Assert.Equal(30, result.Item2); }
[Fact] public void TestNonPalindromeReturnsFalseAndZero() { var method = typeof(Method_id_55).GetMethod("IsPalindrome", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var result = ((bool, int))method.Invoke(null, new object[] { "hello" }); Assert.False(result.Item1); Assert.Equal(0, result.Item2); }
[Fact] public void TestTwoDifferentCharactersReturnsFalseAndZero() { var method = typeof(Method_id_55).GetMethod("IsPalindrome", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var result = ((bool, int))method.Invoke(null, new object[] { "ab" }); Assert.False(result.Item1); Assert.Equal(0, result.Item2); }
[Fact] public void TestOnlyPunctuationAndWhitespaceReturnsTrueAndLength() { var method = typeof(Method_id_55).GetMethod("IsPalindrome", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static); var result = ((bool, int))method.Invoke(null, new object[] { "! ,." }); Assert.True(result.Item1); Assert.Equal(4, result.Item2); }

    }
}
