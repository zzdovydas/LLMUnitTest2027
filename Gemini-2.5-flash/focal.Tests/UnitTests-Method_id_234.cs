using Xunit;

namespace focal.Tests
{
    public class Method_id_234Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsWithinRangeReturnsMessageWhenValueIsLessThanMin() { decimal decMin = 10m; decimal decMax = 20m; string strTestValue = "5"; string strControlName = "Quantity"; string expectedMessage = "Quantity must be between 10 and 20 per order.\n"; string actualMessage; actualMessage = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsWithinRangeReturnsMessageWhenValueIsGreaterThanMax() { decimal decMin = 10m; decimal decMax = 20m; string strTestValue = "25"; string strControlName = "Price"; string expectedMessage = "Price must be between 10 and 20 per order.\n"; string actualMessage; actualMessage = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsWithinRangeReturnsEmptyStringWhenValueIsEqualToMin() { decimal decMin = 10m; decimal decMax = 20m; string strTestValue = "10"; string strControlName = "Amount"; string expectedMessage = ""; string actualMessage; actualMessage = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsWithinRangeReturnsEmptyStringWhenValueIsEqualToMax() { decimal decMin = 10m; decimal decMax = 20m; string strTestValue = "20"; string strControlName = "Weight"; string expectedMessage = ""; string actualMessage; actualMessage = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsWithinRangeReturnsEmptyStringWhenValueIsWithinRange() { decimal decMin = 10m; decimal decMax = 20m; string strTestValue = "15"; string strControlName = "Volume"; string expectedMessage = ""; string actualMessage; actualMessage = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsWithinRangeReturnsMessageWhenMinEqualsMaxAndValueIsLessThan() { decimal decMin = 50m; decimal decMax = 50m; string strTestValue = "49"; string strControlName = "Score"; string expectedMessage = "Score must be between 50 and 50 per order.\n"; string actualMessage; actualMessage = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsWithinRangeReturnsMessageWhenMinEqualsMaxAndValueIsGreaterThan() { decimal decMin = 50m; decimal decMax = 50m; string strTestValue = "51"; string strControlName = "Rating"; string expectedMessage = "Rating must be between 50 and 50 per order.\n"; string actualMessage; actualMessage = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal(expectedMessage, actualMessage); }
[Fact] public void IsWithinRangeReturnsEmptyStringWhenMinEqualsMaxAndValueIsEqual() { decimal decMin = 50m; decimal decMax = 50m; string strTestValue = "50"; string strControlName = "Level"; string expectedMessage = ""; string actualMessage; actualMessage = Method_id_234.IsWithinRange(strTestValue, strControlName, decMin, decMax); Assert.Equal(expectedMessage, actualMessage); }

    }
}
