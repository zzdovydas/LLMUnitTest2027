using Xunit;

namespace focal.Tests
{
    public class Method_id_237Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatchingFirstAddressReturnsEmptyMessage() { var strTestValue = "  paris  "; var strTestControlName = "City"; var strAddress1 = "PARIS"; var strAddress2 = "London"; var actual = Method_id_237.IsCorrectCity(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(string.Empty, actual); }
[Fact] public void TestMatchingSecondAddressReturnsEmptyMessage() { var strTestValue = " london "; var strTestControlName = "City"; var strAddress1 = "Paris"; var strAddress2 = "LONDON"; var actual = Method_id_237.IsCorrectCity(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(string.Empty, actual); }
[Fact] public void TestNonMatchingCityReturnsExpectedMessage() { var strTestValue = "  Madrid "; var strTestControlName = "City"; var strAddress1 = "Paris"; var strAddress2 = "London"; var actual = Method_id_237.IsCorrectCity(strTestValue, strTestControlName, strAddress1, strAddress2); var expected = "Order cannot be delivered to MADRID. Orders can only be delivered to either PARIS or LONDON.\n"; Assert.Equal(expected, actual); }
[Fact] public void TestWhitespaceCityMatchesEmptyAddress() { var strTestValue = "   "; var strTestControlName = "City"; var strAddress1 = string.Empty; var strAddress2 = "London"; var actual = Method_id_237.IsCorrectCity(strTestValue, strTestControlName, strAddress1, strAddress2); Assert.Equal(string.Empty, actual); }
[Fact] public void TestNullControlNameDoesNotAffectResult() { var strTestValue = "Madrid"; string strTestControlName = null; var strAddress1 = "Paris"; var strAddress2 = "London"; var actual = Method_id_237.IsCorrectCity(strTestValue, strTestControlName, strAddress1, strAddress2); var expected = "Order cannot be delivered to MADRID. Orders can only be delivered to either PARIS or LONDON.\n"; Assert.Equal(expected, actual); }
[Fact] public void TestNullCityThrowsNullReferenceException() { string strTestValue = null; var strTestControlName = "City"; var strAddress1 = "Paris"; var strAddress2 = "London"; Assert.Throws<System.NullReferenceException>(() => Method_id_237.IsCorrectCity(strTestValue, strTestControlName, strAddress1, strAddress2)); }
[Fact] public void TestNullFirstAddressThrowsNullReferenceException() { var strTestValue = "Paris"; var strTestControlName = "City"; string strAddress1 = null; var strAddress2 = "London"; Assert.Throws<System.NullReferenceException>(() => Method_id_237.IsCorrectCity(strTestValue, strTestControlName, strAddress1, strAddress2)); }
[Fact] public void TestNullSecondAddressThrowsNullReferenceException() { var strTestValue = "Paris"; var strTestControlName = "City"; var strAddress1 = "Paris"; string strAddress2 = null; Assert.Throws<System.NullReferenceException>(() => Method_id_237.IsCorrectCity(strTestValue, strTestControlName, strAddress1, strAddress2)); }

    }
}
