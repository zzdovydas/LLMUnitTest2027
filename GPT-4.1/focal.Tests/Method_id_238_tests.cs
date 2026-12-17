using Xunit;

namespace focal.Tests
{
    public class Method_id_238Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsCorrectStateReturnsEmptyStringWhenInputMatchesAddress() { string testValue = " NY "; string controlName = "control"; string address = "ny"; string result = Method_id_238.IsCorrectState(testValue, controlName, address); Assert.Equal("", result); }
[Fact] public void IsCorrectStateReturnsErrorMessageWhenInputDoesNotMatchAddress() { string testValue = "CA"; string controlName = "control"; string address = "NY"; string expectedMessage = "Order cannot be delivered to CA. Orders can only be delivered within NY Please enter a valid abbreviation.\n"; string result = Method_id_238.IsCorrectState(testValue, controlName, address); Assert.Equal(expectedMessage, result); }
[Fact] public void IsCorrectStateTrimsAndCleansUpCaseForComparison() { string testValue = "  ca  "; string controlName = "irrelevant"; string address = "Ca"; string result = Method_id_238.IsCorrectState(testValue, controlName, address); Assert.Equal("", result); }
[Fact] public void IsCorrectStateReturnsErrorMessageWhenTestValueIsEmptyAndAddressIsNot() { string testValue = "   "; string controlName = "irrelevant"; string address = "TX"; string expectedMessage = "Order cannot be delivered to . Orders can only be delivered within TX Please enter a valid abbreviation.\n"; string result = Method_id_238.IsCorrectState(testValue, controlName, address); Assert.Equal(expectedMessage, result); }
[Fact] public void IsCorrectStateReturnsErrorMessageWhenAddressIsEmptyAndTestValueIsNot() { string testValue = "CA"; string controlName = "irrelevant"; string address = "   "; string expectedMessage = "Order cannot be delivered to CA. Orders can only be delivered within  Please enter a valid abbreviation.\n"; string result = Method_id_238.IsCorrectState(testValue, controlName, address); Assert.Equal(expectedMessage, result); }
[Fact] public void IsCorrectStateReturnsEmptyStringWhenBothTestValueAndAddressAreEmpty() { string testValue = "  "; string controlName = "irrelevant"; string address = "  "; string result = Method_id_238.IsCorrectState(testValue, controlName, address); Assert.Equal("", result); }

    }
}
