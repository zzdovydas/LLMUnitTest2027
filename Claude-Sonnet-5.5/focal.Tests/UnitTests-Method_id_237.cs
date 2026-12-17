using Xunit;

namespace focal.Tests
{
    public class Method_id_237Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatchesAddress1ReturnsEmpty() { string result = Method_id_237.IsCorrectCity("paris", "ctl", "Paris", "London"); Assert.Equal("", result); }
[Fact] public void TestMatchesAddress2ReturnsEmpty() { string result = Method_id_237.IsCorrectCity("london", "ctl", "Paris", "London"); Assert.Equal("", result); }
[Fact] public void TestTrimsWhitespaceAndMatches() { string result = Method_id_237.IsCorrectCity("  Paris  ", "ctl", "paris", "london"); Assert.Equal("", result); }
[Fact] public void TestNoMatchReturnsMessage() { string result = Method_id_237.IsCorrectCity("berlin", "ctl", "Paris", "London"); Assert.Equal("Order cannot be delivered to BERLIN. Orders can only be delivered to either PARIS or LONDON.\n", result); }
[Fact] public void TestEmptyValueNoMatchReturnsMessage() { string result = Method_id_237.IsCorrectCity("   ", "ctl", "Paris", "London"); Assert.Equal("Order cannot be delivered to . Orders can only be delivered to either PARIS or LONDON.\n", result); }
[Fact] public void TestNullTestValueThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_237.IsCorrectCity(null, "ctl", "Paris", "London")); }
[Fact] public void TestNullAddress1ThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_237.IsCorrectCity("paris", "ctl", null, "London")); }
[Fact] public void TestNullAddress2ThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_237.IsCorrectCity("paris", "ctl", "Paris", null)); }

    }
}
