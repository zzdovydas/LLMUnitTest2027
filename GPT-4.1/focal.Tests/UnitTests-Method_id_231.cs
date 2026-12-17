using Xunit;

namespace focal.Tests
{
    public class Method_id_231Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void IsPresentEmptyStringReturnsRequiredMessage() {
    string testValue = "  ";
    string controlName = "FieldName";
    string result = Method_id_231.IsPresent(testValue, controlName);
    Assert.Equal("FieldName is a required field.\n", result);
}
[Fact]
public void IsPresentNonEmptyStringReturnsEmpty() {
    string testValue = "abc";
    string controlName = "Name";
    string result = Method_id_231.IsPresent(testValue, controlName);
    Assert.Equal("", result);
}
[Fact]
public void IsPresentBlankWithTabsAndSpacesReturnsRequiredMessage() {
    string testValue = " \t \n ";
    string controlName = "InputControl";
    string result = Method_id_231.IsPresent(testValue, controlName);
    Assert.Equal("InputControl is a required field.\n", result);
}
[Fact]
public void IsPresentAlreadyTrimmedEmptyStringReturnsRequiredMessage() {
    string testValue = "";
    string controlName = "TestInput";
    string result = Method_id_231.IsPresent(testValue, controlName);
    Assert.Equal("TestInput is a required field.\n", result);
}
[Fact]
public void IsPresentWhitespaceStringReturnsRequiredMessage() {
    string testValue = "   ";
    string controlName = "WhitespaceInput";
    string result = Method_id_231.IsPresent(testValue, controlName);
    Assert.Equal("WhitespaceInput is a required field.\n", result);
}

    }
}
