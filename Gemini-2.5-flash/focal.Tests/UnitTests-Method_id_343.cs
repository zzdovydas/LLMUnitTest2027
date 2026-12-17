using Xunit;

namespace focal.Tests
{
    public class Method_id_343Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRotateZeroDegrees() { Vector2 vector = new Vector2(1, 0); float angle = 0; Vector2 rotatedVector = Method_id_343.Rotate(vector, angle); Assert.Equal(vector.X, rotatedVector.X, 0.0001f); Assert.Equal(vector.Y, rotatedVector.Y, 0.0001f); }
[Fact] public void TestRotate90DegreesPositiveX() { Vector2 vector = new Vector2(1, 0); float angle = 90; Vector2 expectedVector = new Vector2(0, 1); Vector2 rotatedVector = Method_id_343.Rotate(vector, angle); Assert.Equal(expectedVector.X, rotatedVector.X, 0.0001f); Assert.Equal(expectedVector.Y, rotatedVector.Y, 0.0001f); }
[Fact] public void TestRotate180DegreesPositiveX() { Vector2 vector = new Vector2(1, 0); float angle = 180; Vector2 expectedVector = new Vector2(-1, 0); Vector2 rotatedVector = Method_id_343.Rotate(vector, angle); Assert.Equal(expectedVector.X, rotatedVector.X, 0.0001f); Assert.Equal(expectedVector.Y, rotatedVector.Y, 0.0001f); }
[Fact] public void TestRotate270DegreesPositiveX() { Vector2 vector = new Vector2(1, 0); float angle = 270; Vector2 expectedVector = new Vector2(0, -1); Vector2 rotatedVector = Method_id_343.Rotate(vector, angle); Assert.Equal(expectedVector.X, rotatedVector.X, 0.0001f); Assert.Equal(expectedVector.Y, rotatedVector.Y, 0.0001f); }
[Fact] public void TestRotate360DegreesPositiveX() { Vector2 vector = new Vector2(1, 0); float angle = 360; Vector2 expectedVector = new Vector2(1, 0); Vector2 rotatedVector = Method_id_343.Rotate(vector, angle); Assert.Equal(expectedVector.X, rotatedVector.X, 0.0001f); Assert.Equal(expectedVector.Y, rotatedVector.Y, 0.0001f); }
[Fact] public void TestRotateNegative90DegreesPositiveX() { Vector2 vector = new Vector2(1, 0); float angle = -90; Vector2 expectedVector = new Vector2(0, -1); Vector2 rotatedVector = Method_id_343.Rotate(vector, angle); Assert.Equal(expectedVector.X, rotatedVector.X, 0.0001f); Assert.Equal(expectedVector.Y, rotatedVector.Y, 0.0001f); }
[Fact] public void TestRotateArbitraryAngleNonAxialVector() { Vector2 vector = new Vector2(1, 1); float angle = 45; Vector2 expectedVector = new Vector2(0, (float)Math.Sqrt(2)); Vector2 rotatedVector = Method_id_343.Rotate(vector, angle); Assert.Equal(expectedVector.X, rotatedVector.X, 0.0001f); Assert.Equal(expectedVector.Y, rotatedVector.Y, 0.0001f); }
[Fact] public void TestRotateVectorWithNegativeComponents() { Vector2 vector = new Vector2(-1, -1); float angle = 90; Vector2 expectedVector = new Vector2(1, -1); Vector2 rotatedVector = Method_id_343.Rotate(vector, angle); Assert.Equal(expectedVector.X, rotatedVector.X, 0.0001f); Assert.Equal(expectedVector.Y, rotatedVector.Y, 0.0001f); }
[Fact] public void TestRotateWithZeroVector() { Vector2 vector = new Vector2(0, 0); float angle = 123.45f; Vector2 expectedVector = new Vector2(0, 0); Vector2 rotatedVector = Method_id_343.Rotate(vector, angle); Assert.Equal(expectedVector.X, rotatedVector.X, 0.0001f); Assert.Equal(expectedVector.Y, rotatedVector.Y, 0.0001f); }

    }
}
