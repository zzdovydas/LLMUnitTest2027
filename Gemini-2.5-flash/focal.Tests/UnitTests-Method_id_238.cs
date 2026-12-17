using Xunit;

namespace focal.Tests
{
    public class Method_id_238Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ValuesAreDifferentAndReturnErrorMessage() { string strTestValue = "NY"; string strTestControlName = "StateControl"; string strAddress = "CA"; string expectedMessage = "Order cannot be delivered to NY. Orders can only be delivered within CA Please enter a valid abbreviation.\n"; string actualMessage = Method_id_238.IsCorrectState(strTestValue, strTestControlName, strAddress); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void ValuesAreSameAndReturnEmptyString() { string strTestValue = "CA"; string strTestControlName = "StateControl"; string strAddress = "CA"; string expectedMessage = ""; string actualMessage = Method_id_238.IsCorrectState(strTestValue, strTestControlName, strAddress); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void ValuesAreSameWithMixedCaseAndTrimAndReturnEmptyString() { string strTestValue = " ca "; string strTestControlName = "StateControl"; string strAddress = "CA"; string expectedMessage = ""; string actualMessage = Method_id_238.IsCorrectState(strTestValue, strTestControlName, strAddress); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void EmptyTestValueReturnsErrorMessage() { string strTestValue = ""; string strTestControlName = "StateControl"; string strAddress = "CA"; string expectedMessage = "Order cannot be delivered to . Orders can only be delivered within CA Please enter a valid abbreviation.\n"; string actualMessage = Method_id_238.IsCorrectState(strTestValue, strTestControlName, strAddress); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void BothEmptyOrWhitespaceReturnEmptyString() { string strTestValue = "   "; string strTestControlName = "StateControl"; string strAddress = ""; string expectedMessage = ""; string actualMessage = Method_id_238.IsCorrectState(strTestValue, strTestControlName, strAddress); Assert.Equal(expectedMessage, actualMessage); }

    }
}
