using Xunit;

namespace focal.Tests
{
    public class Method_id_239Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValueIsAddress1ReturnsEmptyString() { string strTestValue = "usa "; string strTestControlName = "irrelevant"; string strAddress1 = "USA"; string strAddress2 = "CANADA"; var result = Method_id_239.IsCorrectCountry(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(string.Empty, result); }
[Fact] public void TestValueIsAddress2ReturnsEmptyString() { string strTestValue = "canada"; string strTestControlName = "irrelevant"; string strAddress1 = "USA"; string strAddress2 = "CANADA"; var result = Method_id_239.IsCorrectCountry(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(string.Empty, result); }
[Fact] public void TestValueNotMatchingReturnsErrorMessage() { string strTestValue = "mexico"; string strTestControlName = "irrelevant"; string strAddress1 = "USA"; string strAddress2 = "CANADA"; var result = Method_id_239.IsCorrectCountry(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal("Order cannot be delivered to MEXICO\nOrders can only be delivered to either USA or CANADA.\n", result); }
[Fact] public void TestValueWithWhitespaceAndCaseInsensitiveMatching() { string strTestValue = "  usa  "; string strTestControlName = "irrelevant"; string strAddress1 = "usa"; string strAddress2 = "canada"; var result = Method_id_239.IsCorrectCountry(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(string.Empty, result); }
[Fact] public void TestAllEmptyStringsReturnsErrorMessage() { string strTestValue = ""; string strTestControlName = "irrelevant"; string strAddress1 = ""; string strAddress2 = ""; var result = Method_id_239.IsCorrectCountry(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal("Order cannot be delivered to \nOrders can only be delivered to either  or .\n", result); }

    }
}
