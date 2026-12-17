using Xunit;

namespace focal.Tests
{
    public class Method_id_343Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRotateZeroVectorReturnsZero() {
    var vector = new Vector2(0, 0);
    float angle = 45f;
    var result = Method_id_343.Rotate(vector, angle);
    Assert.Equal(new Vector2(0, 0), result);
}
[Fact] public void TestRotateByZeroDegreesReturnsSameVector() {
    var vector = new Vector2(1, 2);
    float angle = 0f;
    var result = Method_id_343.Rotate(vector, angle);
    Assert.Equal(vector, result);
}
[Fact] public void TestRotateByNinetyDegrees() {
    var vector = new Vector2(1, 0);
    float angle = 90f;
    var result = Method_id_343.Rotate(vector, angle);
    Assert.Equal(new Vector2(0, 1), result, new Vector2Comparer(1e-6f));
}
[Fact] public void TestRotateByNegativeNinetyDegrees() {
    var vector = new Vector2(1, 0);
    float angle = -90f;
    var result = Method_id_343.Rotate(vector, angle);
    Assert.Equal(new Vector2(0, -1), result, new Vector2Comparer(1e-6f));
}
[Fact] public void TestRotateWithNegativeVectorAndAngle() {
    var vector = new Vector2(-3, 4);
    float angle = -45f;
    var result = Method_id_343.Rotate(vector, angle);
    var radians = angle * (float)Math.PI / 180;
    var ca = (float)Math.Cos(radians);
    var sa = (float)Math.Sin(radians);
    var expected = new Vector2(ca * vector.X - sa * vector.Y, sa * vector.X + ca * vector.Y);
    Assert.Equal(expected, result, new Vector2Comparer(1e-6f));
}
[Fact] public void TestRotateByThreeSixtyReturnsSameVector() {
    var vector = new Vector2(7, -2);
    float angle = 360f;
    var result = Method_id_343.Rotate(vector, angle);
    Assert.Equal(vector, result, new Vector2Comparer(1e-6f));
}

    }
}
