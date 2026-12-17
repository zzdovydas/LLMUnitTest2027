using Xunit;

namespace focal.Tests
{
    public class Method_id_239Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatchesAddress1ReturnsEmptyMessage() { string result = Method_id_239.IsCorrectCountry("usa", "txtCountry", "USA", "Canada"); Assert.Equal("", result); }
[Fact] public void TestMatchesAddress2ReturnsEmptyMessage() { string result = Method_id_239.IsCorrectCountry("canada", "txtCountry", "USA", "Canada"); Assert.Equal("", result); }
[Fact] public void TestTrimsWhitespaceAndMatchesReturnsEmptyMessage() { string result = Method_id_239.IsCorrectCountry("  usa  ", "txtCountry", "usa", "canada"); Assert.Equal("", result); }
[Fact] public void TestNoMatchReturnsErrorMessage() { string result = Method_id_239.IsCorrectCountry(" france ", "txtCountry", "usa", "canada"); string expected = "Order cannot be delivered to FRANCE\nOrders can only be delivered to either USA or CANADA.\n"; Assert.Equal(expected, result); }
[Fact] public void TestEmptyTestValueReturnsErrorMessage() { string result = Method_id_239.IsCorrectCountry("", "txtCountry", "USA", "CANADA"); string expected = "Order cannot be delivered to \nOrders can only be delivered to either USA or CANADA.\n"; Assert.Equal(expected, result); }
[Fact] public void TestNullTestValueThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_239.IsCorrectCountry(null, "txtCountry", "USA", "CANADA")); }
[Fact] public void TestNullAddress1ThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_239.IsCorrectCountry("USA", "txtCountry", null, "CANADA")); }
[Fact] public void TestNullAddress2ThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_239.IsCorrectCountry("USA", "txtCountry", "USA", null)); }

    }
}
