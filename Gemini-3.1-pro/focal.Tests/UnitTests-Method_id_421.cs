using Xunit;

namespace focal.Tests
{
    public class Method_id_421Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCharToBitsWithUppercaseGReturnsTrueFalse() { char input = 'G'; bool[] result = Method_id_421.CharToBits(input); Assert.NotNull(result); Assert.Equal(2, result.Length); Assert.True(result[0]); Assert.False(result[1]); }
[Fact] public void TestCharToBitsWithUppercaseCReturnsTrueTrue() { char input = 'C'; bool[] result = Method_id_421.CharToBits(input); Assert.NotNull(result); Assert.Equal(2, result.Length); Assert.True(result[0]); Assert.True(result[1]); }
[Fact] public void TestCharToBitsWithUppercaseTReturnsFalseTrue() { char input = 'T'; bool[] result = Method_id_421.CharToBits(input); Assert.NotNull(result); Assert.Equal(2, result.Length); Assert.False(result[0]); Assert.True(result[1]); }
[Fact] public void TestCharToBitsWithUppercaseAReturnsFalseFalse() { char input = 'A'; bool[] result = Method_id_421.CharToBits(input); Assert.NotNull(result); Assert.Equal(2, result.Length); Assert.False(result[0]); Assert.False(result[1]); }
[Fact] public void TestCharToBitsWithLowercaseGReturnsTrueFalse() { char input = 'g'; bool[] result = Method_id_421.CharToBits(input); Assert.NotNull(result); Assert.Equal(2, result.Length); Assert.True(result[0]); Assert.False(result[1]); }
[Fact] public void TestCharToBitsWithLowercaseCReturnsTrueTrue() { char input = 'c'; bool[] result = Method_id_421.CharToBits(input); Assert.NotNull(result); Assert.Equal(2, result.Length); Assert.True(result[0]); Assert.True(result[1]); }
[Fact] public void TestCharToBitsWithLowercaseTReturnsFalseTrue() { char input = 't'; bool[] result = Method_id_421.CharToBits(input); Assert.NotNull(result); Assert.Equal(2, result.Length); Assert.False(result[0]); Assert.True(result[1]); }
[Fact] public void TestCharToBitsWithSpecialCharacterReturnsFalseFalse() { char input = '!'; bool[] result = Method_id_421.CharToBits(input); Assert.NotNull(result); Assert.Equal(2, result.Length); Assert.False(result[0]); Assert.False(result[1]); }

    }
}
