using Xunit;

namespace focal.Tests
{
    public class Method_id_342Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CalculateReturnsMarchEasterDate() { var expected = new DateTime(2018, 3, 26, 0, 0, 0, DateTimeKind.Utc); var actual = Method_id_342.Calculate(2018); Assert.Equal(expected, actual); Assert.Equal(DateTimeKind.Utc, actual.Kind); }
[Fact] public void CalculateReturnsAprilEasterDate() { var expected = new DateTime(2024, 4, 22, 0, 0, 0, DateTimeKind.Utc); var actual = Method_id_342.Calculate(2024); Assert.Equal(expected, actual); Assert.Equal(DateTimeKind.Utc, actual.Kind); }
[Fact] public void CalculateSupportsMinimumValidYear() { var expected = new DateTime(1, 3, 27, 0, 0, 0, DateTimeKind.Utc); var actual = Method_id_342.Calculate(1); Assert.Equal(expected, actual); Assert.Equal(DateTimeKind.Utc, actual.Kind); }
[Fact] public void CalculateSupportsMaximumValidYear() { var expected = new DateTime(9999, 4, 15, 0, 0, 0, DateTimeKind.Utc); var actual = Method_id_342.Calculate(9999); Assert.Equal(expected, actual); Assert.Equal(DateTimeKind.Utc, actual.Kind); }
[Theory] [InlineData(0)] [InlineData(-1)] [InlineData(int.MinValue)] public void CalculateThrowsForYearBelowValidRange(int year) { var act = new Action(() => Method_id_342.Calculate(year)); var exception = Assert.Throws<ArgumentOutOfRangeException>(act); Assert.NotNull(exception); }
[Theory] [InlineData(10000)] [InlineData(int.MaxValue)] public void CalculateThrowsForYearAboveValidRange(int year) { var act = new Action(() => Method_id_342.Calculate(year)); var exception = Assert.Throws<ArgumentOutOfRangeException>(act); Assert.NotNull(exception); }

    }
}
