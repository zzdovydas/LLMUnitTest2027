using Xunit;

namespace focal.Tests
{
    public class Method_id_275Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsTrue() { string input = ""; bool result = Method_id_275.chechIfNumber(input); Assert.True(result); }
[Fact] public void TestAllDigitsReturnsTrue() { string input = "1234567890"; bool result = Method_id_275.chechIfNumber(input); Assert.True(result); }
[Fact] public void TestCharLessThan48ReturnsFalse() { string input = "12/34"; bool result = Method_id_275.chechIfNumber(input); Assert.False(result); }
[Fact] public void TestCharGreaterThan57ReturnsFalse() { string input = "12:34"; bool result = Method_id_275.chechIfNumber(input); Assert.False(result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_275.chechIfNumber(input)); }

    }
}
