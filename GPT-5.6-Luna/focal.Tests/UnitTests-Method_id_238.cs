using Xunit;

namespace focal.Tests
{
    public class Method_id_238Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatchingValuesReturnEmptyMessage() { var strTestValue = "  ca  "; var strTestControlName = (string)null; var strAddress = "CA"; var result = Method_id_238.IsCorrectState(strTestValue, strTestControlName, strAddress); Assert.Equal(string.Empty, result); }
[Fact] public void TestDifferentValuesReturnDeliveryErrorMessage() { var strTestValue = " ny "; var strTestControlName = "State"; var strAddress = "ca"; var result = Method_id_238.IsCorrectState(strTestValue, strTestControlName, strAddress); Assert.Equal("Order cannot be delivered to NY. Orders can only be delivered within CA Please enter a valid abbreviation.\n", result); }
[Fact] public void TestWhitespaceValueAndEmptyAddressReturnEmptyMessage() { var strTestValue = " \t\r\n "; var strTestControlName = "State"; var strAddress = string.Empty; var result = Method_id_238.IsCorrectState(strTestValue, strTestControlName, strAddress); Assert.Equal(string.Empty, result); }
[Fact] public void TestAddressWhitespaceIsNotTrimmed() { var strTestValue = "ca"; var strTestControlName = "State"; var strAddress = "CA "; var result = Method_id_238.IsCorrectState(strTestValue, strTestControlName, strAddress); Assert.Equal("Order cannot be delivered to CA. Orders can only be delivered within CA  Please enter a valid abbreviation.\n", result); }
[Fact] public void TestNullTestValueThrowsNullReferenceException() { var strTestValue = (string)null; var strTestControlName = "State"; var strAddress = "CA"; Assert.Throws<NullReferenceException>(() => Method_id_238.IsCorrectState(strTestValue, strTestControlName, strAddress)); }
[Fact] public void TestNullAddressThrowsNullReferenceException() { var strTestValue = "CA"; var strTestControlName = "State"; var strAddress = (string)null; Assert.Throws<NullReferenceException>(() => Method_id_238.IsCorrectState(strTestValue, strTestControlName, strAddress)); }

    }
}
