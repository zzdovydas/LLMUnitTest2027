using Xunit;

namespace focal.Tests
{
    public class Method_id_2Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSquareRootNormal() { var instance = new Method_id_2(); var result = instance.unaryCalculate("âˆš", "4", 8); var expectedParts = Math.Sqrt(4).ToString().Split('.'); var remain = 8 - expectedParts[0].Length - 1; var expected = Math.Sqrt(4).ToString("N" + remain); Assert.Equal(expected, result); }
[Fact] public void TestSquareRootError() { var instance = new Method_id_2(); var result = instance.unaryCalculate("âˆš", "1000000000", 2); Assert.Equal("E", result); }
[Fact] public void TestReciprocalNormal() { var instance = new Method_id_2(); var result = instance.unaryCalculate("1/x", "2", 8); var expectedParts = (1.0 / 2.0).ToString().Split('.'); var remain = 8 - expectedParts[0].Length - 1; var expected = (1.0 / 2.0).ToString("N" + remain); Assert.Equal(expected, result); }
[Fact] public void TestReciprocalZero() { var instance = new Method_id_2(); var result = instance.unaryCalculate("1/x", "0", 8); Assert.Equal("E", result); }
[Fact] public void TestReciprocalError() { var instance = new Method_id_2(); var result = instance.unaryCalculate("1/x", "1E-4", 2); Assert.Equal("E", result); }
[Fact] public void TestUnknownOperation() { var instance = new Method_id_2(); var result = instance.unaryCalculate("unknown", "4", 8); Assert.Equal("E", result); }

    }
}
