using Xunit;

namespace focal.Tests
{
    public class Method_id_342Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestCalculateReturnsCorrectEasterDateForYear2000() { int year = 2000; DateTime result = Method_id_342.Calculate(year); Assert.Equal(new DateTime(2000, 4, 23, 0, 0, 0, DateTimeKind.Utc), result); }
[Fact] internal void TestCalculateReturnsCorrectEasterDateForYear2024() { int year = 2024; DateTime result = Method_id_342.Calculate(year); Assert.Equal(new DateTime(2024, 3, 31, 0, 0, 0, DateTimeKind.Utc), result); }
[Fact] internal void TestCalculateReturnsCorrectEasterDateForYear1900() { int year = 1900; DateTime result = Method_id_342.Calculate(year); Assert.Equal(new DateTime(1900, 4, 15, 0, 0, 0, DateTimeKind.Utc), result); }
[Fact] internal void TestCalculateReturnsCorrectEasterDateForYear2025() { int year = 2025; DateTime result = Method_id_342.Calculate(year); Assert.Equal(new DateTime(2025, 4, 20, 0, 0, 0, DateTimeKind.Utc), result); }
[Fact] internal void TestCalculateReturnsCorrectEasterDateForYear1583() { int year = 1583; DateTime result = Method_id_342.Calculate(year); Assert.Equal(new DateTime(1583, 4, 10, 0, 0, 0, DateTimeKind.Utc), result); }
[Fact] internal void TestCalculateReturnsCorrectEasterDateForYear2099() { int year = 2099; DateTime result = Method_id_342.Calculate(year); Assert.Equal(new DateTime(2099, 4, 12, 0, 0, 0, DateTimeKind.Utc), result); }
[Fact] internal void TestCalculateReturnsCorrectEasterDateForYear2019() { int year = 2019; DateTime result = Method_id_342.Calculate(year); Assert.Equal(new DateTime(2019, 4, 21, 0, 0, 0, DateTimeKind.Utc), result); }
[Fact] internal void TestCalculateReturnsCorrectEasterDateForYear1() { int year = 1; DateTime result = Method_id_342.Calculate(year); Assert.Equal(new DateTime(1, 4, 9, 0, 0, 0, DateTimeKind.Utc), result); }
[Fact] internal void TestCalculateReturnsDateWithUtcKind() { int year = 2023; DateTime result = Method_id_342.Calculate(year); Assert.Equal(DateTimeKind.Utc, result.Kind); }
[Fact] internal void TestCalculateReturnsDateWithZeroTime() { int year = 2023; DateTime result = Method_id_342.Calculate(year); Assert.Equal(0, result.Hour); Assert.Equal(0, result.Minute); Assert.Equal(0, result.Second); }

    }
}
