using Xunit;

namespace focal.Tests
{
    public class Method_id_421Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestCharacterGReturnsCorrectBitPattern() { var result = Method_id_421.CharToBits('G'); Assert.True(result[0]); Assert.False(result[1]); }
[Fact] internal void TestCharacterCReturnsCorrectBitPattern() { var result = Method_id_421.CharToBits('C'); Assert.True(result[0]); Assert.True(result[1]); }
[Fact] internal void TestCharacterTReturnsCorrectBitPattern() { var result = Method_id_421.CharToBits('T'); Assert.False(result[0]); Assert.True(result[1]); }
[Fact] internal void TestCharacterAReturnsCorrectBitPattern() { var result = Method_id_421.CharToBits('A'); Assert.False(result[0]); Assert.False(result[1]); }
[Fact] internal void TestLowercaseGReturnsCorrectBitPattern() { var result = Method_id_421.CharToBits('g'); Assert.True(result[0]); Assert.False(result[1]); }
[Fact] internal void TestLowercaseCReturnsCorrectBitPattern() { var result = Method_id_421.CharToBits('c'); Assert.True(result[0]); Assert.True(result[1]); }
[Fact] internal void TestLowercaseTReturnsCorrectBitPattern() { var result = Method_id_421.CharToBits('t'); Assert.False(result[0]); Assert.True(result[1]); }
[Fact] internal void TestLowercaseAReturnsCorrectBitPattern() { var result = Method_id_421.CharToBits('a'); Assert.False(result[0]); Assert.False(result[1]); }
[Fact] internal void TestReturnsArrayOfLengthTwo() { var result = Method_id_421.CharToBits('G'); Assert.Equal(2, result.Length); }
[Fact] internal void TestNonDnaCharacterReturnsAllFalse() { var result = Method_id_421.CharToBits('X'); Assert.False(result[0]); Assert.False(result[1]); }

    }
}
