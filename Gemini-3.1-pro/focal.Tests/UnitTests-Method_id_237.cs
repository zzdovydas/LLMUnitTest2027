using Xunit;

namespace focal.Tests
{
    public class Method_id_237Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestIsCorrectCityMatchesAddress1ReturnsEmptyString() { string testValue = "  new york  "; string controlName = "city"; string address1 = "New York"; string address2 = "Boston"; string result = Method_id_237.IsCorrectCity(testValue, controlName, address1, address2); Assert.Equal(string.Empty, result); }
[Fact] public void TestIsCorrectCityMatchesAddress2ReturnsEmptyString() { string testValue = "boston"; string controlName = "city"; string address1 = "New York"; string address2 = "Boston"; string result = Method_id_237.IsCorrectCity(testValue, controlName, address1, address2); Assert.Equal(string.Empty, result); }
[Fact] public void TestIsCorrectCityDoesNotMatchReturnsErrorMessage() { string testValue = "Chicago"; string controlName = "city"; string address1 = "New York"; string address2 = "Boston"; string result = Method_id_237.IsCorrectCity(testValue, controlName, address1, address2); Assert.Equal("Order cannot be delivered to CHICAGO. Orders can only be delivered to either NEW YORK or BOSTON.\n", result); }
[Fact] public void TestIsCorrectCityNullTestValueThrowsNullReferenceException() { string testValue = null; string controlName = "city"; string address1 = "New York"; string address2 = "Boston"; Assert.Throws<NullReferenceException>(() => Method_id_237.IsCorrectCity(testValue, controlName, address1, address2)); }
[Fact] public void TestIsCorrectCityNullAddress1ThrowsNullReferenceException() { string testValue = "New York"; string controlName = "city"; string address1 = null; string address2 = "Boston"; Assert.Throws<NullReferenceException>(() => Method_id_237.IsCorrectCity(testValue, controlName, address1, address2)); }
[Fact] public void TestIsCorrectCityNullAddress2ThrowsNullReferenceException() { string testValue = "New York"; string controlName = "city"; string address1 = "New York"; string address2 = null; Assert.Throws<NullReferenceException>(() => Method_id_237.IsCorrectCity(testValue, controlName, address1, address2)); }

    }
}
