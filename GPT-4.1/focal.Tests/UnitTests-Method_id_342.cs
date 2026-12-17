using Xunit;

namespace focal.Tests
{
    public class Method_id_342Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(2023, 2023, 4, 9)] [InlineData(2024, 2024, 3, 31)] [InlineData(2000, 2000, 4, 23)] [InlineData(1900, 1900, 4, 15)] [InlineData(1583, 1583, 4, 10)] [InlineData(2099, 2099, 4, 12)] public void TestKnownEasterDates(int year, int expectedYear, int expectedMonth, int expectedDay) { var actual = Method_id_342.Calculate(year); Assert.Equal(new DateTime(expectedYear, expectedMonth, expectedDay, 0, 0, 0, DateTimeKind.Utc), actual); }
[Fact] public void TestEasterDateMinimumSupportedYear() { int year = 1583; var expected = new DateTime(1583, 4, 10, 0, 0, 0, DateTimeKind.Utc); var actual = Method_id_342.Calculate(year); Assert.Equal(expected, actual); }
[Fact] public void TestEasterDateMaximumSupportedYear() { int year = 9999; var actual = Method_id_342.Calculate(year); Assert.IsType<DateTime>(actual); Assert.Equal(year, actual.Year); }
[Fact] public void TestThrowsArgumentOutOfRangeForYearBelowSupported() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_342.Calculate(1)); }
[Fact] public void TestThrowsArgumentOutOfRangeForYearAboveSupported() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_342.Calculate(10000)); }

    }
}
