using Xunit;

namespace focal.Tests
{
    public class Method_id_55Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullInputThrowsNullReferenceException() { var method = typeof(Method_id_55).GetMethod("IsPalindrome", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var exception = Assert.Throws<System.Reflection.TargetInvocationException>(() => method.Invoke(null, new object[] { null })); Assert.IsType<NullReferenceException>(exception.InnerException); }
[Fact] void TestEmptyInputReturnsTrueAndZeroLength() { var method = typeof(Method_id_55).GetMethod("IsPalindrome", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = string.Empty; var result = ((bool, int))method.Invoke(null, new object[] { input }); Assert.Equal((true, 0), result); }
[Fact] void TestSingleCharacterReturnsTrueAndOriginalLength() { var method = typeof(Method_id_55).GetMethod("IsPalindrome", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = "A"; var result = ((bool, int))method.Invoke(null, new object[] { input }); Assert.Equal((true, input.Length), result); }
[Fact] void TestWhitespaceAndPunctuationOnlyInputReturnsTrueAndOriginalLength() { var method = typeof(Method_id_55).GetMethod("IsPalindrome", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = " \t!?"; var result = ((bool, int))method.Invoke(null, new object[] { input }); Assert.Equal((true, input.Length), result); }
[Fact] void TestCaseInsensitiveFilteredPalindromeReturnsTrueAndOriginalLength() { var method = typeof(Method_id_55).GetMethod("IsPalindrome", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = "A man, a plan, a canal: Panama"; var result = ((bool, int))method.Invoke(null, new object[] { input }); Assert.Equal((true, input.Length), result); }
[Fact] void TestNonPalindromeReturnsFalseAndZero() { var method = typeof(Method_id_55).GetMethod("IsPalindrome", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static); var input = "ab"; var result = ((bool, int))method.Invoke(null, new object[] { input }); Assert.Equal((false, 0), result); }

    }
}
