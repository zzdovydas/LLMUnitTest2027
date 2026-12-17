using Xunit;

namespace focal.Tests
{
    public class Method_id_233Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestValidDecimalReturnsEmptyMessage()
{
    var value = "123.45";
    var controlName = "Amount";

    var result = Method_id_233.IsDecimal(value, controlName);

    Assert.Equal(string.Empty, result);
}
[Fact]
void TestInvalidDecimalReturnsValidationMessage()
{
    var value = "not a decimal";
    var controlName = "Amount";

    var result = Method_id_233.IsDecimal(value, controlName);

    Assert.Equal("Amount must be a valid decimal value.\n", result);
}
[Fact]
void TestNullValueReturnsValidationMessage()
{
    string value = null;
    var controlName = "Amount";

    var result = Method_id_233.IsDecimal(value, controlName);

    Assert.Equal("Amount must be a valid decimal value.\n", result);
}
[Fact]
void TestEmptyValueReturnsValidationMessage()
{
    var value = string.Empty;
    var controlName = "Amount";

    var result = Method_id_233.IsDecimal(value, controlName);

    Assert.Equal("Amount must be a valid decimal value.\n", result);
}
[Fact]
void TestWhitespaceOnlyValueReturnsValidationMessage()
{
    var value = "   ";
    var controlName = "Amount";

    var result = Method_id_233.IsDecimal(value, controlName);

    Assert.Equal("Amount must be a valid decimal value.\n", result);
}
[Fact]
void TestWhitespacePaddedDecimalReturnsEmptyMessage()
{
    var value = " 123.45 ";
    var controlName = "Amount";

    var result = Method_id_233.IsDecimal(value, controlName);

    Assert.Equal(string.Empty, result);
}

    }
}
