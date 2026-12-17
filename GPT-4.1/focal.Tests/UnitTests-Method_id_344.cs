using Xunit;

namespace focal.Tests
{
    public class Method_id_344Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsZero() { var result = Method_id_344.GetSum(""); Assert.Equal(0, result); }
[Fact] public void TestSingleDigitEvenIndexNoDouble() { var result = Method_id_344.GetSum("1"); Assert.Equal(2, result); }
[Fact] public void TestSingleDigitOddIndexNoDouble() { var result = Method_id_344.GetSum("2"); Assert.Equal(2, result); }
[Fact] public void TestMultipleDigitsNoReductionNeeded() { var result = Method_id_344.GetSum("21"); Assert.Equal(5, result); }
[Fact] public void TestDigitWithDoublingAndReduction() { var result = Method_id_344.GetSum("92"); Assert.Equal(11, result); }
[Fact] public void TestAllNines() { var result = Method_id_344.GetSum("999"); Assert.Equal(27, result); }
[Fact] public void TestDoublingAndReductionForLargeValues() { var result = Method_id_344.GetSum("9876543210"); Assert.Equal(60, result); }

    }
}
