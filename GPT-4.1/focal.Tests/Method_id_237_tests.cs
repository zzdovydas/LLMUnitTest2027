using Xunit;

namespace focal.Tests
{
    public class Method_id_237Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCorrectCityReturnsEmptyString() { var result = Method_id_237.IsCorrectCity("New York", "control", "New York", "Los Angeles"); Assert.Equal(string.Empty, result); }
[Fact] public void TestCorrectCityWithCaseInsensitiveMatchAddress2ReturnsEmptyString() { var result = Method_id_237.IsCorrectCity("los angeles", "control", "New York", "Los Angeles"); Assert.Equal(string.Empty, result); }
[Fact] public void TestIncorrectCityReturnsErrorMessage() { var result = Method_id_237.IsCorrectCity("Chicago", "control", "New York", "Los Angeles"); Assert.Equal("Order cannot be delivered to CHICAGO. Orders can only be delivered to either NEW YORK or LOS ANGELES.\n", result); }
[Fact] public void TestTrimsInputValue() { var result = Method_id_237.IsCorrectCity("   New York  ", "control", "New York", "Los Angeles"); Assert.Equal(string.Empty, result); }
[Fact] public void TestEmptyInputAllEmptyDoesNotMatch() { var result = Method_id_237.IsCorrectCity("", "control", "", ""); Assert.Equal(string.Empty, result); }
[Fact] public void TestEmptyInputValueDoesNotMatchNonEmptyAddress() { var result = Method_id_237.IsCorrectCity(" ", "control", "CityOne", "CityTwo"); Assert.Equal("Order cannot be delivered to . Orders can only be delivered to either CITYONE or CITYTWO.\n", result); }

    }
}
