using Xunit;

namespace focal.Tests
{
    public class Method_id_233Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsDecimalWithValidDecimalReturnsEmptyString() { var input = "123.45"; var controlName = "Amount"; var result = Method_id_233.IsDecimal(input, controlName); Assert.Equal(string.Empty, result); }
[Fact] public void IsDecimalWithInvalidDecimalReturnsErrorMessage() { var input = "abc"; var controlName = "Amount"; var result = Method_id_233.IsDecimal(input, controlName); Assert.Equal("Amount must be a valid decimal value.\n", result); }
[Fact] public void IsDecimalWithEmptyStringReturnsErrorMessage() { var input = string.Empty; var controlName = "Price"; var result = Method_id_233.IsDecimal(input, controlName); Assert.Equal("Price must be a valid decimal value.\n", result); }
[Fact] public void IsDecimalWithNullInputReturnsErrorMessage() { var input = null; var controlName = "Thing"; var result = Method_id_233.IsDecimal(input, controlName); Assert.Equal("Thing must be a valid decimal value.\n", result); }
[Fact] public void IsDecimalWithWhitespaceReturnsErrorMessage() { var input = "   "; var controlName = "Total"; var result = Method_id_233.IsDecimal(input, controlName); Assert.Equal("Total must be a valid decimal value.\n", result); }
[Fact] public void IsDecimalWithNegativeNumberReturnsEmptyString() { var input = "-42.0"; var controlName = "Discount"; var result = Method_id_233.IsDecimal(input, controlName); Assert.Equal(string.Empty, result); }
[Fact] public void IsDecimalWithControlNameEmptyProducesMessageWithPrefix() { var input = "NaN"; var controlName = string.Empty; var result = Method_id_233.IsDecimal(input, controlName); Assert.Equal(" must be a valid decimal value.\n", result); }

    }
}
