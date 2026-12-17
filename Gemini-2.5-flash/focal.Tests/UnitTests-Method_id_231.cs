using Xunit;

namespace focal.Tests
{
    public class Method_id_231Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsPresentReturnsMessageForEmptyString() { string strTestValue = ""; string strControlName = "FirstName"; string expectedMessage = "FirstName is a required field.\n"; string actualMessage = Method_id_231.IsPresent(strTestValue, strControlName); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsPresentReturnsMessageForWhitespaceString() { string strTestValue = "   "; string strControlName = "LastName"; string expectedMessage = "LastName is a required field.\n"; string actualMessage = Method_id_231.IsPresent(strTestValue, strControlName); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsPresentReturnsEmptyStringForNonEmptyValue() { string strTestValue = "someValue"; string strControlName = "Address"; string expectedMessage = ""; string actualMessage = Method_id_231.IsPresent(strTestValue, strControlName); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsPresentReturnsEmptyStringForNonEmptyValueWithWhitespace() { string strTestValue = "  anotherValue  "; string strControlName = "City"; string expectedMessage = ""; string actualMessage = Method_id_231.IsPresent(strTestValue, strControlName); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsPresentThrowsNullReferenceExceptionForNullTestValue() { string strTestValue = null; string strControlName = "State"; Assert.Throws<System.NullReferenceException>(() => Method_id_231.IsPresent(strTestValue, strControlName)); }

    }
}
