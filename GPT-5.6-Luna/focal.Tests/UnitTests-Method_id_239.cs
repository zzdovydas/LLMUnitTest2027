using Xunit;

namespace focal.Tests
{
    public class Method_id_239Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMismatchedCountryReturnsDeliveryMessage() { string strTestValue = "  france "; string strTestControlName = "Country"; string strAddress1 = "Canada"; string strAddress2 = "Mexico"; string result = Method_id_239.IsCorrectCountry(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal("Order cannot be delivered to FRANCE\nOrders can only be delivered to either CANADA or MEXICO.\n", result); }
[Fact] public void TestCountryMatchingFirstAddressReturnsEmptyMessage() { string strTestValue = "  canada "; string strTestControlName = "Country"; string strAddress1 = "Canada"; string strAddress2 = "Mexico"; string result = Method_id_239.IsCorrectCountry(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(string.Empty, result); }
[Fact] public void TestCountryMatchingSecondAddressReturnsEmptyMessage() { string strTestValue = " mexico "; string strTestControlName = "Country"; string strAddress1 = "Canada"; string strAddress2 = "MEXICO"; string result = Method_id_239.IsCorrectCountry(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(string.Empty, result); }
[Fact] public void TestWhitespaceCountryMatchingEmptyFirstAddressReturnsEmptyMessage() { string strTestValue = "   "; string strTestControlName = "Country"; string strAddress1 = string.Empty; string strAddress2 = "Canada"; string result = Method_id_239.IsCorrectCountry(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(string.Empty, result); }
[Fact] public void TestNullCountryThrowsNullReferenceException() { string strTestControlName = "Country"; string strAddress1 = "Canada"; string strAddress2 = "Mexico"; Assert.Throws<NullReferenceException>(() => Method_id_239.IsCorrectCountry(null, strTestControlName, strAddress1, strAddress2)); }

    }
}
