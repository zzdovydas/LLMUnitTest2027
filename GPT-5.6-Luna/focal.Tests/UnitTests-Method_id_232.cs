using Xunit;

namespace focal.Tests
{
    public class Method_id_232Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestValidIntegerReturnsEmptyMessage()
{
    string input = "12345";
    string controlName = "Age";

    string result = Method_id_232.IsInteger(input, controlName);

    Assert.Equal(string.Empty, result);
}
[Fact]
void TestValidIntegerWithWhitespaceAndSignReturnsEmptyMessage()
{
    string input = "  +42  ";
    string controlName = "Count";

    string result = Method_id_232.IsInteger(input, controlName);

    Assert.Equal(string.Empty, result);
}
[Fact]
void TestMaximumInt64ReturnsEmptyMessage()
{
    string input = "9223372036854775807";
    string controlName = "Value";

    string result = Method_id_232.IsInteger(input, controlName);

    Assert.Equal(string.Empty, result);
}
[Fact]
void TestMinimumInt64ReturnsEmptyMessage()
{
    string input = "-9223372036854775808";
    string controlName = "Value";

    string result = Method_id_232.IsInteger(input, controlName);

    Assert.Equal(string.Empty, result);
}
[Fact]
void TestNullInputReturnsValidationMessage()
{
    string input = null;
    string controlName = "Age";

    string result = Method_id_232.IsInteger(input, controlName);

    Assert.Equal("Age must be a valid integer value.\n", result);
}
[Fact]
void TestEmptyInputReturnsValidationMessage()
{
    string input = string.Empty;
    string controlName = "Age";

    string result = Method_id_232.IsInteger(input, controlName);

    Assert.Equal("Age must be a valid integer value.\n", result);
}
[Fact]
void TestWhitespaceInputReturnsValidationMessage()
{
    string input = "   ";
    string controlName = "Age";

    string result = Method_id_232.IsInteger(input, controlName);

    Assert.Equal("Age must be a valid integer value.\n", result);
}
[Fact]
void TestNonNumericInputReturnsValidationMessage()
{
    string input = "abc";
    string controlName = "Age";

    string result = Method_id_232.IsInteger(input, controlName);

    Assert.Equal("Age must be a valid integer value.\n", result);
}
[Fact]
void TestDecimalInputReturnsValidationMessage()
{
    string input = "12.5";
    string controlName = "Amount";

    string result = Method_id_232.IsInteger(input, controlName);

    Assert.Equal("Amount must be a valid integer value.\n", result);
}
[Fact]
void TestOverflowInputReturnsValidationMessage()
{
    string input = "9223372036854775808";
    string controlName = "Value";

    string result = Method_id_232.IsInteger(input, controlName);

    Assert.Equal("Value must be a valid integer value.\n", result);
}
[Fact]
void TestNullControlNameReturnsMessageWithoutControlName()
{
    string input = "not an integer";
    string controlName = null;

    string result = Method_id_232.IsInteger(input, controlName);

    Assert.Equal(" must be a valid integer value.\n", result);
}

    }
}
