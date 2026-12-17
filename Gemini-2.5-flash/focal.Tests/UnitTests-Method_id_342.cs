using Xunit;

namespace focal.Tests
{
    public class Method_id_342Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(2000, 4, 17)] [InlineData(2024, 4, 23)] [InlineData(1999, 3, 29)] public void CalculatesEasterCorrectlyForVariousYears(int year, int expectedMonth, int expectedDay) { DateTime expectedDate = new(year, expectedMonth, expectedDay, 0, 0, 0, DateTimeKind.Utc); DateTime result = Method_id_342.Calculate(year); Assert.Equal(expectedDate.Year, result.Year); Assert.Equal(expectedDate.Month, result.Month); Assert.Equal(expectedDate.Day, result.Day); Assert.Equal(expectedDate.Hour, result.Hour); Assert.Equal(expectedDate.Minute, result.Minute); Assert.Equal(expectedDate.Second, result.Second); Assert.Equal(expectedDate.Kind, result.Kind); }

    }
}
