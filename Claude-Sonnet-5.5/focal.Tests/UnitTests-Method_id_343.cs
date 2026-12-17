using Xunit;

namespace focal.Tests
{
    public class Method_id_343Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRotateZeroDegreesReturnsSameVector() { var vector = new Vector2(3f, 4f); var result = Method_id_343.Rotate(vector, 0f); Assert.Equal(3f, result.X, 4); Assert.Equal(4f, result.Y, 4); }
[Fact] public void TestRotateNinetyDegrees() { var vector = new Vector2(1f, 0f); var result = Method_id_343.Rotate(vector, 90f); Assert.Equal(0f, result.X, 4); Assert.Equal(1f, result.Y, 4); }
[Fact] public void TestRotateOneEightyDegrees() { var vector = new Vector2(1f, 2f); var result = Method_id_343.Rotate(vector, 180f); Assert.Equal(-1f, result.X, 4); Assert.Equal(-2f, result.Y, 4); }
[Fact] public void TestRotateNegativeNinetyDegrees() { var vector = new Vector2(1f, 0f); var result = Method_id_343.Rotate(vector, -90f); Assert.Equal(0f, result.X, 4); Assert.Equal(-1f, result.Y, 4); }
[Fact] public void TestRotateThreeSixtyDegreesReturnsSameVector() { var vector = new Vector2(2f, -5f); var result = Method_id_343.Rotate(vector, 360f); Assert.Equal(2f, result.X, 3); Assert.Equal(-5f, result.Y, 3); }
[Fact] public void TestRotateZeroVectorReturnsZeroVector() { var vector = new Vector2(0f, 0f); var result = Method_id_343.Rotate(vector, 45f); Assert.Equal(0f, result.X, 4); Assert.Equal(0f, result.Y, 4); }
[Fact] public void TestRotateFortyFiveDegrees() { var vector = new Vector2(1f, 0f); var result = Method_id_343.Rotate(vector, 45f); var expected = (float)Math.Sqrt(2) / 2f; Assert.Equal(expected, result.X, 4); Assert.Equal(expected, result.Y, 4); }

    }
}
