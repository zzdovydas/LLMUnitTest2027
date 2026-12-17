using Xunit;

namespace focal.Tests
{
    public class Method_id_238Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatchingStateReturnsEmptyMessage() { string testValue = "CA"; string controlName = "txtState"; string address = "CA"; string result = Method_id_238.IsCorrectState(testValue, controlName, address); Assert.Equal("", result); }
[Fact] public void TestCaseInsensitiveAndTrimmedMatchReturnsEmptyMessage() { string testValue = "  ca  "; string controlName = "txtState"; string address = "Ca"; string result = Method_id_238.IsCorrectState(testValue, controlName, address); Assert.Equal("", result); }
[Fact] public void TestMismatchedStateReturnsErrorMessage() { string testValue = "ny"; string controlName = "txtState"; string address = "ca"; string result = Method_id_238.IsCorrectState(testValue, controlName, address); Assert.Equal("Order cannot be delivered to NY. Orders can only be delivered within CA Please enter a valid abbreviation.\n", result); }
[Fact] public void TestEmptyTestValueReturnsErrorMessage() { string testValue = "   "; string controlName = "txtState"; string address = "tx"; string result = Method_id_238.IsCorrectState(testValue, controlName, address); Assert.Equal("Order cannot be delivered to . Orders can only be delivered within TX Please enter a valid abbreviation.\n", result); }
[Fact] public void TestNullTestValueThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_238.IsCorrectState(null, "txtState", "CA")); }
[Fact] public void TestNullAddressThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_238.IsCorrectState("CA", "txtState", null)); }

    }
}
