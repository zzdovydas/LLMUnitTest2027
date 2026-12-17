using Xunit;

namespace focal.Tests
{
    public class Method_id_342Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCalculateYear2000ReturnsApril17() { var expected = new DateTime(2000, 4, 17, 0, 0, 0, DateTimeKind.Utc); var result = Method_id_342.Calculate(2000); Assert.Equal(expected, result); }
[Fact] public void TestCalculateYear2020ReturnsApril6() { var expected = new DateTime(2020, 4, 6, 0, 0, 0, DateTimeKind.Utc); var result = Method_id_342.Calculate(2020); Assert.Equal(expected, result); }
[Fact] public void TestCalculateYear2021ReturnsApril19() { var expected = new DateTime(2021, 4, 19, 0, 0, 0, DateTimeKind.Utc); var result = Method_id_342.Calculate(2021); Assert.Equal(expected, result); }
[Fact] public void TestCalculateYear2010ReturnsMarch22() { var expected = new DateTime(2010, 3, 22, 0, 0, 0, DateTimeKind.Utc); var result = Method_id_342.Calculate(2010); Assert.Equal(expected, result); }
[Fact] public void TestCalculateReturnsUtcKind() { var result = Method_id_342.Calculate(2020); Assert.Equal(DateTimeKind.Utc, result.Kind); Assert.Equal(2020, result.Year); Assert.Equal(TimeSpan.Zero, result.TimeOfDay); }
[Theory] [InlineData(2000, 4, 17)] [InlineData(2010, 3, 22)] [InlineData(2020, 4, 6)] [InlineData(2021, 4, 19)] public void TestCalculateMultipleYears(int year, int month, int day) { var result = Method_id_342.Calculate(year); Assert.Equal(year, result.Year); Assert.Equal(month, result.Month); Assert.Equal(day, result.Day); }

    }
}
