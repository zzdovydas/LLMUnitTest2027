using Xunit;

namespace focal.Tests
{
    public class Method_id_237Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsCorrectCityReturnsMessageWhenCityIsIncorrect() { string strTestValue = "London"; string strTestControlName = "CityInput"; string strAddress1 = "New York"; string strAddress2 = "Paris"; string expectedMessage = "Order cannot be delivered to LONDON. Orders can only be delivered to either NEW YORK or PARIS.\n"; string actualMessage = Method_id_237.IsCorrectCity(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsCorrectCityReturnsEmptyWhenCityMatchesAddress1() { string strTestValue = "New York"; string strTestControlName = "CityInput"; string strAddress1 = "New York"; string strAddress2 = "Paris"; string expectedMessage = ""; string actualMessage = Method_id_237.IsCorrectCity(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsCorrectCityReturnsEmptyWhenCityMatchesAddress2() { string strTestValue = "Paris"; string strTestControlName = "CityInput"; string strAddress1 = "New York"; string strAddress2 = "Paris"; string expectedMessage = ""; string actualMessage = Method_id_237.IsCorrectCity(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsCorrectCityHandlesTrimAndToUpperWhenIncorrect() { string strTestValue = "  london  "; string strTestControlName = "CityInput"; string strAddress1 = "New York"; string strAddress2 = "Paris"; string expectedMessage = "Order cannot be delivered to LONDON. Orders can only be delivered to either NEW YORK or PARIS.\n"; string actualMessage = Method_id_237.IsCorrectCity(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsCorrectCityHandlesTrimAndToUpperWhenMatchingAddress1() { string strTestValue = "  new york  "; string strTestControlName = "CityInput"; string strAddress1 = "NEW YORK"; string strAddress2 = "PARIS"; string expectedMessage = ""; string actualMessage = Method_id_237.IsCorrectCity(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsCorrectCityHandlesTrimAndToUpperWhenMatchingAddress2() { string strTestValue = "  paris  "; string strTestControlName = "CityInput"; string strAddress1 = "NEW YORK"; string strAddress2 = "PARIS"; string expectedMessage = ""; string actualMessage = Method_id_237.IsCorrectCity(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(expectedMessage, actualMessage); }

    }
}
