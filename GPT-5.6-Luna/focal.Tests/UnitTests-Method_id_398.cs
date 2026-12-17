using Xunit;

namespace focal.Tests
{
    public class Method_id_398Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestZeroIterationsReturnsOriginalCharacter()
{
    var m = 5;
    var k = 0;
    var n = 0;
    var actual = Method_id_398.FindCharacterBinary(m, k, n);
    Assert.Equal(1, actual);
}
[Fact]
void TestZeroInputTransformsZeroCharacter()
{
    var m = 0;
    var k = 1;
    var n = 1;
    var actual = Method_id_398.FindCharacterBinary(m, k, n);
    Assert.Equal(1, actual);
}
[Fact]
void TestOneInputTransformsOneCharacter()
{
    var m = 1;
    var k = 0;
    var n = 1;
    var actual = Method_id_398.FindCharacterBinary(m, k, n);
    Assert.Equal(1, actual);
}
[Fact]
void TestMixedBinaryInputTransformsBothCharacterBranches()
{
    var m = 2;
    var k = 3;
    var n = 1;
    var actual = Method_id_398.FindCharacterBinary(m, k, n);
    Assert.Equal(1, actual);
}
[Fact]
void TestMultipleIterationsReturnExpectedCharacter()
{
    var m = 5;
    var k = 11;
    var n = 2;
    var actual = Method_id_398.FindCharacterBinary(m, k, n);
    Assert.Equal(1, actual);
}
[Fact]
void TestNegativeIterationCountLeavesBinaryRepresentationUnchanged()
{
    var m = 5;
    var k = 1;
    var n = -1;
    var actual = Method_id_398.FindCharacterBinary(m, k, n);
    Assert.Equal(0, actual);
}
[Fact]
void TestMinimumIntegerUsesThirtyTwoBitBinaryRepresentation()
{
    var m = int.MinValue;
    var k = 0;
    var n = 0;
    var actual = Method_id_398.FindCharacterBinary(m, k, n);
    Assert.Equal(1, actual);
}
[Fact]
void TestNegativeCharacterIndexThrowsArgumentOutOfRangeException()
{
    var m = 5;
    var k = -1;
    var n = 0;
    var act = new System.Action(() => Method_id_398.FindCharacterBinary(m, k, n));
    Assert.Throws<System.ArgumentOutOfRangeException>(act);
}
[Fact]
void TestCharacterIndexPastEndThrowsArgumentOutOfRangeException()
{
    var m = 5;
    var k = 3;
    var n = 0;
    var act = new System.Action(() => Method_id_398.FindCharacterBinary(m, k, n));
    Assert.Throws<System.ArgumentOutOfRangeException>(act);
}

    }
}
