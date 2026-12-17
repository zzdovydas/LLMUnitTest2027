using Xunit;

namespace focal.Tests
{
    public class Method_id_344Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsZero() { var result = Method_id_344.GetSum(string.Empty); Assert.Equal(0, result); }
[Fact] internal void TestSingleDigitZero() { var result = Method_id_344.GetSum("0"); Assert.Equal(0, result); }
[Fact] internal void TestSingleDigitNonZero() { var result = Method_id_344.GetSum("5"); Assert.Equal(1, result); }
[Fact] internal void TestSingleDigitDoubledLessThanTen() { var result = Method_id_344.GetSum("4"); Assert.Equal(8, result); }
[Fact] internal void TestSingleDigitDoubledGreaterThanNine() { var result = Method_id_344.GetSum("9"); Assert.Equal(9, result); }
[Fact] internal void TestTwoDigitsFirstDoubled() { var result = Method_id_344.GetSum("12"); Assert.Equal(4, result); }
[Fact] internal void TestTwoDigitsFirstDoubledExceedsNine() { var result = Method_id_344.GetSum("92"); Assert.Equal(11, result); }
[Fact] internal void TestThreeDigitsEvenIndexDoubled() { var result = Method_id_344.GetSum("123"); Assert.Equal(8, result); }
[Fact] internal void TestThreeDigitsWithDoubledExceedingNine() { var result = Method_id_344.GetSum("999"); Assert.Equal(21, result); }
[Fact] internal void TestFourDigitsAlternatingPattern() { var result = Method_id_344.GetSum("1234"); Assert.Equal(13, result); }
[Fact] internal void TestLongerNumberWithMixedDigits() { var result = Method_id_344.GetSum("123456789"); Assert.Equal(67, result); }
[Fact] internal void TestAllZeros() { var result = Method_id_344.GetSum("0000"); Assert.Equal(0, result); }
[Fact] internal void TestAllNines() { var result = Method_id_344.GetSum("9999"); Assert.Equal(36, result); }
[Fact] internal void TestEvenLengthNumberDoubledAtEvenIndices() { var result = Method_id_344.GetSum("5555"); Assert.Equal(20, result); }
[Fact] internal void TestOddLengthNumberDoubledAtOddIndices() { var result = Method_id_344.GetSum("55555"); Assert.Equal(25, result); }
[Fact] internal void TestLuhnAlgorithmValidNumber() { var result = Method_id_344.GetSum("79927398713"); Assert.Equal(70, result); }

    }
}
