using Xunit;

namespace focal.Tests
{
    public class Method_id_239Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValueNotMatchingEitherAddressGeneratesErrorMessage() { string strTestValue = "Germany"; string strTestControlName = "Country"; string strAddress1 = "USA"; string strAddress2 = "Canada"; string expectedMessage = "Order cannot be delivered to GERMANY\nOrders can only be delivered to either USA or CANADA.\n"; string actualMessage = Method_id_239.IsCorrectCountry(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void TestValueMatchingAddress1ReturnsEmptyMessage() { string strTestValue = " usa "; string strTestControlName = "Country"; string strAddress1 = "USA"; string strAddress2 = "Canada"; string expectedMessage = ""; string actualMessage = Method_id_239.IsCorrectCountry(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void TestValueMatchingAddress2ReturnsEmptyMessage() { string strTestValue = "canada "; string strTestControlName = "Country"; string strAddress1 = "USA"; string strAddress2 = "Canada"; string expectedMessage = ""; string actualMessage = Method_id_239.IsCorrectCountry(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void TestValueNotMatchingWithEmptyAddressesGeneratesErrorMessage() { string strTestValue = "Argentina"; string strTestControlName = "Country"; string strAddress1 = ""; string strAddress2 = ""; string expectedMessage = "Order cannot be delivered to ARGENTINA\nOrders can only be delivered to either  or .\n"; string actualMessage = Method_id_239.IsCorrectCountry(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void TestEmptyTestValueNotMatchingGeneratesErrorMessage() { string strTestValue = " "; string strTestControlName = "Country"; string strAddress1 = "USA"; string strAddress2 = "Canada"; string expectedMessage = "Order cannot be delivered to \nOrders can only be delivered to either USA or CANADA.\n"; string actualMessage = Method_id_239.IsCorrectCountry(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(expectedMessage, actualMessage); }

    }
}
