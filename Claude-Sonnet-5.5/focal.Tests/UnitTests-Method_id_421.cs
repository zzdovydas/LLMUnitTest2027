using Xunit;

namespace focal.Tests
{
    public class Method_id_421Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUpperGReturnsTrueFalse() { bool[] result = Method_id_421.CharToBits('G'); Assert.Equal(new[] { true, false }, result); }
[Fact] public void TestUpperCReturnsTrueTrue() { bool[] result = Method_id_421.CharToBits('C'); Assert.Equal(new[] { true, true }, result); }
[Fact] public void TestUpperTReturnsFalseTrue() { bool[] result = Method_id_421.CharToBits('T'); Assert.Equal(new[] { false, true }, result); }
[Fact] public void TestUpperAReturnsFalseFalse() { bool[] result = Method_id_421.CharToBits('A'); Assert.Equal(new[] { false, false }, result); }
[Fact] public void TestLowerGReturnsTrueFalse() { bool[] result = Method_id_421.CharToBits('g'); Assert.Equal(new[] { true, false }, result); }
[Fact] public void TestLowerCReturnsTrueTrue() { bool[] result = Method_id_421.CharToBits('c'); Assert.Equal(new[] { true, true }, result); }
[Fact] public void TestLowerTReturnsFalseTrue() { bool[] result = Method_id_421.CharToBits('t'); Assert.Equal(new[] { false, true }, result); }
[Fact] public void TestLowerAReturnsFalseFalse() { bool[] result = Method_id_421.CharToBits('a'); Assert.Equal(new[] { false, false }, result); }
[Fact] public void TestUnknownCharReturnsFalseFalse() { bool[] result = Method_id_421.CharToBits('X'); Assert.Equal(2, result.Length); Assert.False(result[0]); Assert.False(result[1]); }

    }
}
