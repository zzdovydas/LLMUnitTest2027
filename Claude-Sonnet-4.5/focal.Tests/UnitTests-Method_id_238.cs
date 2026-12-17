using Xunit;

namespace focal.Tests
{
    public class Method_id_238Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatchingValuesReturnsEmptyString() { string result = Method_id_238.IsCorrectState("CA", "State", "CA"); Assert.Equal("", result); }
[Fact] public void TestMismatchingValuesReturnsErrorMessage() { string result = Method_id_238.IsCorrectState("NY", "State", "CA"); Assert.Contains("Order cannot be delivered to NY", result); Assert.Contains("Orders can only be delivered within CA", result); }
[Fact] public void TestLowercaseInputConvertsToUppercaseAndMatches() { string result = Method_id_238.IsCorrectState("ca", "State", "CA"); Assert.Equal("", result); }
[Fact] public void TestLowercaseAddressConvertsToUppercaseAndMatches() { string result = Method_id_238.IsCorrectState("CA", "State", "ca"); Assert.Equal("", result); }
[Fact] public void TestBothLowercaseConvertsToUppercaseAndMatches() { string result = Method_id_238.IsCorrectState("ca", "State", "ca"); Assert.Equal("", result); }
[Fact] public void TestMixedCaseInputConvertsToUppercaseAndMatches() { string result = Method_id_238.IsCorrectState("Ca", "State", "CA"); Assert.Equal("", result); }
[Fact] public void TestValueWithLeadingSpacesTrimmedAndMatches() { string result = Method_id_238.IsCorrectState("  CA", "State", "CA"); Assert.Equal("", result); }
[Fact] public void TestValueWithTrailingSpacesTrimmedAndMatches() { string result = Method_id_238.IsCorrectState("CA  ", "State", "CA"); Assert.Equal("", result); }
[Fact] public void TestValueWithBothSpacesTrimmedAndMatches() { string result = Method_id_238.IsCorrectState("  CA  ", "State", "CA"); Assert.Equal("", result); }
[Fact] public void TestEmptyStringDoesNotMatchReturnsErrorMessage() { string result = Method_id_238.IsCorrectState("", "State", "CA"); Assert.Contains("Order cannot be delivered to", result); Assert.Contains("Orders can only be delivered within CA", result); }
[Fact] public void TestWhitespaceOnlyStringTrimmedToEmptyDoesNotMatch() { string result = Method_id_238.IsCorrectState("   ", "State", "CA"); Assert.Contains("Order cannot be delivered to", result); Assert.Contains("Orders can only be delivered within CA", result); }
[Fact] public void TestMismatchWithLowercaseInputReturnsErrorWithUppercaseValues() { string result = Method_id_238.IsCorrectState("ny", "State", "ca"); Assert.Contains("Order cannot be delivered to NY", result); Assert.Contains("Orders can only be delivered within CA", result); }

    }
}
