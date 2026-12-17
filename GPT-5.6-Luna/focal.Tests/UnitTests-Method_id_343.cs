using Xunit;

namespace focal.Tests
{
    public class Method_id_343Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestZeroAngleReturnsOriginalVector() { var vector = new System.Numerics.Vector2(3f, -4f); var result = Method_id_343.Rotate(vector, 0f); Assert.Equal(vector, result); }
[Fact] void TestNinetyDegreeRotation() { var vector = new System.Numerics.Vector2(1f, 0f); var result = Method_id_343.Rotate(vector, 90f); Assert.Equal(new System.Numerics.Vector2(0f, 1f), result); }
[Fact] void TestNegativeNinetyDegreeRotation() { var vector = new System.Numerics.Vector2(0f, 1f); var result = Method_id_343.Rotate(vector, -90f); Assert.Equal(new System.Numerics.Vector2(1f, 0f), result); }
[Fact] void TestOneHundredEightyDegreeRotation() { var vector = new System.Numerics.Vector2(2.5f, -3.5f); var result = Method_id_343.Rotate(vector, 180f); Assert.Equal(new System.Numerics.Vector2(-2.5f, 3.5f), result); }
[Fact] void TestThreeHundredSixtyDegreeRotationReturnsOriginalVector() { var vector = new System.Numerics.Vector2(-7.25f, 4.5f); var result = Method_id_343.Rotate(vector, 360f); Assert.Equal(vector, result); }
[Fact] void TestArbitraryRotationMatchesRotationMatrix() { var vector = new System.Numerics.Vector2(3f, 4f); var angle = 30f; var radians = angle * (float)Math.PI / 180f; var expected = new System.Numerics.Vector2((float)Math.Cos(radians) * vector.X - (float)Math.Sin(radians) * vector.Y, (float)Math.Sin(radians) * vector.X + (float)Math.Cos(radians) * vector.Y); var result = Method_id_343.Rotate(vector, angle); Assert.Equal(expected, result); }
[Fact] void TestZeroVectorRemainsZeroForArbitraryAngle() { var vector = System.Numerics.Vector2.Zero; var result = Method_id_343.Rotate(vector, 47.5f); Assert.Equal(System.Numerics.Vector2.Zero, result); }
[Fact] void TestQuarterTurnRotatesBothVectorComponents() { var vector = new System.Numerics.Vector2(2f, 3f); var result = Method_id_343.Rotate(vector, 90f); Assert.Equal(new System.Numerics.Vector2(-3f, 2f), result); }

    }
}
