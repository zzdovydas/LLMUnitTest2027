using Xunit;

namespace focal.Tests
{
    public class Method_id_343Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRotateZeroVectorReturnsZero() { var vector = new Vector2(0f, 0f); var result = Method_id_343.Rotate(vector, 45f); Assert.Equal(0f, result.X); Assert.Equal(0f, result.Y); }
[Fact] public void TestRotateVector90DegreesReturnsCorrectVector() { var vector = new Vector2(1f, 0f); var result = Method_id_343.Rotate(vector, 90f); Assert.True(Math.Abs(result.X - 0f) < 0.001f); Assert.True(Math.Abs(result.Y - 1f) < 0.001f); }
[Fact] public void TestRotateVector180DegreesReturnsCorrectVector() { var vector = new Vector2(1f, 0f); var result = Method_id_343.Rotate(vector, 180f); Assert.True(Math.Abs(result.X - (-1f)) < 0.001f); Assert.True(Math.Abs(result.Y - 0f) < 0.001f); }
[Fact] public void TestRotateVectorNegative90DegreesReturnsCorrectVector() { var vector = new Vector2(1f, 0f); var result = Method_id_343.Rotate(vector, -90f); Assert.True(Math.Abs(result.X - 0f) < 0.001f); Assert.True(Math.Abs(result.Y - (-1f)) < 0.001f); }
[Fact] public void TestRotateVector360DegreesReturnsSameVector() { var vector = new Vector2(1f, 1f); var result = Method_id_343.Rotate(vector, 360f); Assert.True(Math.Abs(result.X - 1f) < 0.001f); Assert.True(Math.Abs(result.Y - 1f) < 0.001f); }

    }
}
