using Xunit;

namespace focal.Tests
{
    public class Method_id_238Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatchingStateReturnsEmptyString() { string testValue = "CA"; string controlName = "StateControl"; string address = "CA"; string result = Method_id_238.IsCorrectState(testValue, controlName, address); Assert.Equal(string.Empty, result); }
[Fact] public void TestNonMatchingStateReturnsErrorMessage() { string testValue = "NY"; string controlName = "StateControl"; string address = "CA"; string expectedMessage = "Order cannot be delivered to NY. Orders can only be delivered within CA Please enter a valid abbreviation.\n"; string result = Method_id_238.IsCorrectState(testValue, controlName, address); Assert.Equal(expectedMessage, result); }
[Fact] public void TestMatchingStateWithDifferentCasingAndWhitespaceReturnsEmptyString() { string testValue = "  tx  "; string controlName = "StateControl"; string address = "Tx"; string result = Method_id_238.IsCorrectState(testValue, controlName, address); Assert.Equal(string.Empty, result); }
[Fact] public void TestNullTestValueThrowsNullReferenceException() { string testValue = null; string controlName = "StateControl"; string address = "CA"; Assert.Throws<NullReferenceException>(() => Method_id_238.IsCorrectState(testValue, controlName, address)); }
[Fact] public void TestNullAddressThrowsNullReferenceException() { string testValue = "CA"; string controlName = "StateControl"; string address = null; Assert.Throws<NullReferenceException>(() => Method_id_238.IsCorrectState(testValue, controlName, address)); }

    }
}
