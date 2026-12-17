using Xunit;

namespace focal.Tests
{
    public class Method_id_233Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValidDecimalReturnsEmptyString() { string strTestValue = "123.45"; string strControlName = "Price"; string result = Method_id_233.IsDecimal(strTestValue, strControlName); Assert.Equal(string.Empty, result); }
[Fact] public void TestInvalidDecimalReturnsErrorMessage() { string strTestValue = "abc"; string strControlName = "Quantity"; string result = Method_id_233.IsDecimal(strTestValue, strControlName); Assert.Equal("Quantity must be a valid decimal value.\n", result); }
[Fact] public void TestNullValueReturnsErrorMessage() { string strTestValue = null; string strControlName = "Total"; string result = Method_id_233.IsDecimal(strTestValue, strControlName); Assert.Equal("Total must be a valid decimal value.\n", result); }
[Fact] public void TestEmptyStringReturnsErrorMessage() { string strTestValue = ""; string strControlName = "Field"; string result = Method_id_233.IsDecimal(strTestValue, strControlName); Assert.Equal("Field must be a valid decimal value.\n", result); }

    }
}
