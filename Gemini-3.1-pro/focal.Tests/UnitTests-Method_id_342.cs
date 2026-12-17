using Xunit;

namespace focal.Tests
{
    public class Method_id_342Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCalculateYear2023ReturnsCorrectDate() { DateTime expected = new DateTime(2023, 4, 3, 0, 0, 0, DateTimeKind.Utc); DateTime result = Method_id_342.Calculate(2023); Assert.Equal(expected, result); }
[Fact] public void TestCalculateYear2024ReturnsCorrectDate() { DateTime expected = new DateTime(2024, 4, 22, 0, 0, 0, DateTimeKind.Utc); DateTime result = Method_id_342.Calculate(2024); Assert.Equal(expected, result); }
[Fact] public void TestCalculateYear2025ReturnsCorrectDate() { DateTime expected = new DateTime(2025, 4, 7, 0, 0, 0, DateTimeKind.Utc); DateTime result = Method_id_342.Calculate(2025); Assert.Equal(expected, result); }
[Fact] public void TestCalculateYear9999ReturnsCorrectDate() { DateTime expected = new DateTime(9999, 4, 15, 0, 0, 0, DateTimeKind.Utc); DateTime result = Method_id_342.Calculate(9999); Assert.Equal(expected, result); }
[Fact] public void TestCalculateYearZeroThrowsArgumentOutOfRangeException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_342.Calculate(0)); }

    }
}
