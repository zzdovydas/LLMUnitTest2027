using Xunit;

namespace focal.Tests
{
    public class Method_id_239Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatchingAddress1ReturnsEmptyString() { string result = Method_id_239.IsCorrectCountry("USA", "Country", "USA", "CANADA"); Assert.Equal("", result); }
[Fact] public void TestMatchingAddress2ReturnsEmptyString() { string result = Method_id_239.IsCorrectCountry("CANADA", "Country", "USA", "CANADA"); Assert.Equal("", result); }
[Fact] public void TestNonMatchingCountryReturnsErrorMessage() { string result = Method_id_239.IsCorrectCountry("MEXICO", "Country", "USA", "CANADA"); Assert.Contains("Order cannot be delivered to MEXICO", result); Assert.Contains("Orders can only be delivered to either USA or CANADA", result); }
[Fact] public void TestLowercaseInputMatchesAddress1AfterTrim() { string result = Method_id_239.IsCorrectCountry("usa", "Country", "USA", "CANADA"); Assert.Equal("", result); }
[Fact] public void TestLowercaseInputMatchesAddress2AfterTrim() { string result = Method_id_239.IsCorrectCountry("canada", "Country", "USA", "CANADA"); Assert.Equal("", result); }
[Fact] public void TestInputWithWhitespaceMatchesAfterTrim() { string result = Method_id_239.IsCorrectCountry(" USA ", "Country", "USA", "CANADA"); Assert.Equal("", result); }
[Fact] public void TestInputWithWhitespaceAndLowercaseMatchesAfterTrim() { string result = Method_id_239.IsCorrectCountry(" canada ", "Country", "USA", "CANADA"); Assert.Equal("", result); }
[Fact] public void TestMixedCaseInputMatchesAddress1() { string result = Method_id_239.IsCorrectCountry("UsA", "Country", "USA", "CANADA"); Assert.Equal("", result); }
[Fact] public void TestMixedCaseInputMatchesAddress2() { string result = Method_id_239.IsCorrectCountry("CaNaDa", "Country", "USA", "CANADA"); Assert.Equal("", result); }
[Fact] public void TestEmptyStringReturnsErrorMessage() { string result = Method_id_239.IsCorrectCountry("", "Country", "USA", "CANADA"); Assert.Contains("Order cannot be delivered to", result); }
[Fact] public void TestWhitespaceOnlyReturnsErrorMessage() { string result = Method_id_239.IsCorrectCountry("   ", "Country", "USA", "CANADA"); Assert.Contains("Order cannot be delivered to", result); }
[Fact] public void TestLowercaseAddress1AndAddress2() { string result = Method_id_239.IsCorrectCountry("usa", "Country", "usa", "canada"); Assert.Equal("", result); }
[Fact] public void TestErrorMessageContainsUppercaseCountryName() { string result = Method_id_239.IsCorrectCountry("mexico", "Country", "USA", "CANADA"); Assert.Contains("MEXICO", result); Assert.DoesNotContain("mexico", result); }

    }
}
