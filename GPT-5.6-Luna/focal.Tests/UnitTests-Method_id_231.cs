using Xunit;

namespace focal.Tests
{
    public class Method_id_231Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyValueReturnsRequiredFieldMessage() { string strTestValue = ""; string strControlName = "Username"; string result = Method_id_231.IsPresent(strTestValue, strControlName); Assert.Equal("Username is a required field.\n", result); }
[Fact] void TestWhitespaceOnlyValueReturnsRequiredFieldMessage() { string strTestValue = "   \t\r\n"; string strControlName = "Username"; string result = Method_id_231.IsPresent(strTestValue, strControlName); Assert.Equal("Username is a required field.\n", result); }
[Fact] void TestNonWhitespaceValueReturnsEmptyMessage() { string strTestValue = "Username"; string strControlName = "Username"; string result = Method_id_231.IsPresent(strTestValue, strControlName); Assert.Equal("", result); }
[Fact] void TestValueWithWhitespaceAroundTextReturnsEmptyMessage() { string strTestValue = "  Username  "; string strControlName = "Username"; string result = Method_id_231.IsPresent(strTestValue, strControlName); Assert.Equal("", result); }
[Fact] void TestRequiredMessageUsesControlName() { string strTestValue = "\t"; string strControlName = "First Name"; string result = Method_id_231.IsPresent(strTestValue, strControlName); Assert.Equal("First Name is a required field.\n", result); }
[Fact] void TestNullControlNameProducesRequiredMessageWithEmptyName() { string strTestValue = ""; string strControlName = null; string result = Method_id_231.IsPresent(strTestValue, strControlName); Assert.Equal(" is a required field.\n", result); }
[Fact] void TestNullValueThrowsNullReferenceException() { string strTestValue = null; string strControlName = "Username"; Assert.Throws<System.NullReferenceException>(() => Method_id_231.IsPresent(strTestValue, strControlName)); }

    }
}
