using Xunit;

namespace focal.Tests
{
    public class Method_id_237Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatchingAddress1ReturnsEmptyString() { string result = Method_id_237.IsCorrectCity("Chicago", "City", "CHICAGO", "NEW YORK"); Assert.Equal("", result); }
[Fact] public void TestMatchingAddress2ReturnsEmptyString() { string result = Method_id_237.IsCorrectCity("New York", "City", "CHICAGO", "NEW YORK"); Assert.Equal("", result); }
[Fact] public void TestNonMatchingCityReturnsErrorMessage() { string result = Method_id_237.IsCorrectCity("Los Angeles", "City", "CHICAGO", "NEW YORK"); Assert.Equal("Order cannot be delivered to LOS ANGELES. Orders can only be delivered to either CHICAGO or NEW YORK.\n", result); }
[Fact] public void TestLowercaseMatchingAddress1ReturnsEmptyString() { string result = Method_id_237.IsCorrectCity("chicago", "City", "CHICAGO", "NEW YORK"); Assert.Equal("", result); }
[Fact] public void TestLowercaseMatchingAddress2ReturnsEmptyString() { string result = Method_id_237.IsCorrectCity("new york", "City", "CHICAGO", "NEW YORK"); Assert.Equal("", result); }
[Fact] public void TestMixedCaseMatchingAddress1ReturnsEmptyString() { string result = Method_id_237.IsCorrectCity("ChIcAgO", "City", "CHICAGO", "NEW YORK"); Assert.Equal("", result); }
[Fact] public void TestWithLeadingAndTrailingWhitespaceMatchingAddress1ReturnsEmptyString() { string result = Method_id_237.IsCorrectCity("  Chicago  ", "City", "CHICAGO", "NEW YORK"); Assert.Equal("", result); }
[Fact] public void TestWithLeadingAndTrailingWhitespaceMatchingAddress2ReturnsEmptyString() { string result = Method_id_237.IsCorrectCity("  New York  ", "City", "CHICAGO", "NEW YORK"); Assert.Equal("", result); }
[Fact] public void TestWithLeadingAndTrailingWhitespaceNonMatchingCityReturnsErrorMessage() { string result = Method_id_237.IsCorrectCity("  Los Angeles  ", "City", "CHICAGO", "NEW YORK"); Assert.Equal("Order cannot be delivered to LOS ANGELES. Orders can only be delivered to either CHICAGO or NEW YORK.\n", result); }
[Fact] public void TestEmptyStringReturnsErrorMessage() { string result = Method_id_237.IsCorrectCity("", "City", "CHICAGO", "NEW YORK"); Assert.Equal("Order cannot be delivered to . Orders can only be delivered to either CHICAGO or NEW YORK.\n", result); }
[Fact] public void TestWhitespaceOnlyStringReturnsErrorMessage() { string result = Method_id_237.IsCorrectCity("   ", "City", "CHICAGO", "NEW YORK"); Assert.Equal("Order cannot be delivered to . Orders can only be delivered to either CHICAGO or NEW YORK.\n", result); }
[Fact] public void TestLowercaseAddress1AndAddress2Matching() { string result = Method_id_237.IsCorrectCity("chicago", "City", "chicago", "new york"); Assert.Equal("", result); }
[Fact] public void TestDifferentCaseAddress1AndTestValueMatching() { string result = Method_id_237.IsCorrectCity("CHICAGO", "City", "chicago", "NEW YORK"); Assert.Equal("", result); }

    }
}
