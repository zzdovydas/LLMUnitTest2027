using Xunit;

namespace focal.Tests
{
    public class Method_id_231Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsRequiredMessage() { string result = Method_id_231.IsPresent("", "Name"); Assert.Equal("Name is a required field.\n", result); }
[Fact] public void TestWhitespaceStringReturnsRequiredMessage() { string result = Method_id_231.IsPresent("   ", "Email"); Assert.Equal("Email is a required field.\n", result); }
[Fact] public void TestNonEmptyStringReturnsEmptyMessage() { string result = Method_id_231.IsPresent("value", "Name"); Assert.Equal("", result); }
[Fact] public void TestStringWithSurroundingWhitespaceReturnsEmptyMessage() { string result = Method_id_231.IsPresent("  abc  ", "Name"); Assert.Equal("", result); }
[Fact] public void TestTabAndNewlineOnlyReturnsRequiredMessage() { string result = Method_id_231.IsPresent("\t\n", "Field"); Assert.Equal("Field is a required field.\n", result); }
[Fact] public void TestNullValueThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_231.IsPresent(null, "Name")); }
[Fact] public void TestEmptyControlNameWithEmptyValue() { string result = Method_id_231.IsPresent("", ""); Assert.Equal(" is a required field.\n", result); }

    }
}
