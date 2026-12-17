using Xunit;

namespace focal.Tests
{
    public class Method_id_343Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestRotateZeroDegreesReturnsOriginalVector() { var vector = new Vector2(1.0f, 0.0f); var result = Method_id_343.Rotate(vector, 0.0f); Assert.Equal(1.0f, result.X, 5); Assert.Equal(0.0f, result.Y, 5); }
[Fact] internal void TestRotate90DegreesRotatesVectorCorrectly() { var vector = new Vector2(1.0f, 0.0f); var result = Method_id_343.Rotate(vector, 90.0f); Assert.Equal(0.0f, result.X, 5); Assert.Equal(1.0f, result.Y, 5); }
[Fact] internal void TestRotate180DegreesRotatesVectorCorrectly() { var vector = new Vector2(1.0f, 0.0f); var result = Method_id_343.Rotate(vector, 180.0f); Assert.Equal(-1.0f, result.X, 5); Assert.Equal(0.0f, result.Y, 5); }
[Fact] internal void TestRotate270DegreesRotatesVectorCorrectly() { var vector = new Vector2(1.0f, 0.0f); var result = Method_id_343.Rotate(vector, 270.0f); Assert.Equal(0.0f, result.X, 5); Assert.Equal(-1.0f, result.Y, 5); }
[Fact] internal void TestRotate360DegreesReturnsOriginalVector() { var vector = new Vector2(1.0f, 0.0f); var result = Method_id_343.Rotate(vector, 360.0f); Assert.Equal(1.0f, result.X, 5); Assert.Equal(0.0f, result.Y, 5); }
[Fact] internal void TestRotateNegative90DegreesRotatesVectorCorrectly() { var vector = new Vector2(1.0f, 0.0f); var result = Method_id_343.Rotate(vector, -90.0f); Assert.Equal(0.0f, result.X, 5); Assert.Equal(-1.0f, result.Y, 5); }
[Fact] internal void TestRotate45DegreesRotatesVectorCorrectly() { var vector = new Vector2(1.0f, 0.0f); var result = Method_id_343.Rotate(vector, 45.0f); var expectedX = (float)Math.Cos(45.0 * Math.PI / 180); var expectedY = (float)Math.Sin(45.0 * Math.PI / 180); Assert.Equal(expectedX, result.X, 5); Assert.Equal(expectedY, result.Y, 5); }
[Fact] internal void TestRotateZeroVectorReturnsZeroVector() { var vector = new Vector2(0.0f, 0.0f); var result = Method_id_343.Rotate(vector, 45.0f); Assert.Equal(0.0f, result.X, 5); Assert.Equal(0.0f, result.Y, 5); }
[Fact] internal void TestRotateNonUnitVectorRotatesCorrectly() { var vector = new Vector2(3.0f, 4.0f); var result = Method_id_343.Rotate(vector, 90.0f); Assert.Equal(-4.0f, result.X, 5); Assert.Equal(3.0f, result.Y, 5); }
[Fact] internal void TestRotateNegativeVectorComponentsRotatesCorrectly() { var vector = new Vector2(-1.0f, -1.0f); var result = Method_id_343.Rotate(vector, 180.0f); Assert.Equal(1.0f, result.X, 5); Assert.Equal(1.0f, result.Y, 5); }
[Fact] internal void TestRotateLargeAngleRotatesCorrectly() { var vector = new Vector2(1.0f, 0.0f); var result = Method_id_343.Rotate(vector, 720.0f); Assert.Equal(1.0f, result.X, 5); Assert.Equal(0.0f, result.Y, 5); }
[Fact] internal void TestRotateVerySmallAngleRotatesCorrectly() { var vector = new Vector2(1.0f, 0.0f); var result = Method_id_343.Rotate(vector, 0.001f); var expectedX = (float)Math.Cos(0.001 * Math.PI / 180); var expectedY = (float)Math.Sin(0.001 * Math.PI / 180); Assert.Equal(expectedX, result.X, 5); Assert.Equal(expectedY, result.Y, 5); }

    }
}
