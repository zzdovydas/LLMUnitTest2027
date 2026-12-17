using Xunit;

namespace focal.Tests
{
    public class Method_id_239Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatchesAddress1ReturnsEmptyString() { string testValue = "USA"; string controlName = "CountryControl"; string address1 = "USA"; string address2 = "CANADA"; string result = Method_id_239.IsCorrectCountry(testValue, controlName, address1, address2); Assert.Equal("", result); }
[Fact] public void TestMatchesAddress2ReturnsEmptyString() { string testValue = "CANADA"; string controlName = "CountryControl"; string address1 = "USA"; string address2 = "CANADA"; string result = Method_id_239.IsCorrectCountry(testValue, controlName, address1, address2); Assert.Equal("", result); }
[Fact] public void TestNoMatchReturnsErrorMessage() { string testValue = "MEXICO"; string controlName = "CountryControl"; string address1 = "USA"; string address2 = "CANADA"; string result = Method_id_239.IsCorrectCountry(testValue, controlName, address1, address2); string expected = "Order cannot be delivered to MEXICO\nOrders can only be delivered to either USA or CANADA.\n"; Assert.Equal(expected, result); }
[Fact] public void TestWhitespaceAndLowercaseMatchesReturnsEmptyString() { string testValue = "  usa  "; string controlName = "CountryControl"; string address1 = "USA"; string address2 = "CANADA"; string result = Method_id_239.IsCorrectCountry(testValue, controlName, address1, address2); Assert.Equal("", result); }

    }
}
