using Xunit;

namespace focal.Tests
{
    public class Method_id_458Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMixedValuesReturnsCorrectFractions() { var instance = new Method_id_458(); int[] input = new int[] { 1, 1, 0, -1, -1, -1 }; var result = instance.CountFractions(6, input); Assert.Equal(3, result.Length); Assert.Equal(((decimal)2 / (decimal)6).ToString("N6"), result[0]); Assert.Equal(((decimal)3 / (decimal)6).ToString("N6"), result[1]); Assert.Equal(((decimal)1 / (decimal)6).ToString("N6"), result[2]); }
[Fact] public void TestAllPositiveReturnsOneForPositives() { var instance = new Method_id_458(); int[] input = new int[] { 1, 2, 3, 4 }; var result = instance.CountFractions(4, input); Assert.Equal(1m.ToString("N6"), result[0]); Assert.Equal(0m.ToString("N6"), result[1]); Assert.Equal(0m.ToString("N6"), result[2]); }
[Fact] public void TestAllNegativeReturnsOneForNegatives() { var instance = new Method_id_458(); int[] input = new int[] { -1, -2, -3 }; var result = instance.CountFractions(3, input); Assert.Equal(0m.ToString("N6"), result[0]); Assert.Equal(1m.ToString("N6"), result[1]); Assert.Equal(0m.ToString("N6"), result[2]); }
[Fact] public void TestAllZeroesReturnsOneForZeroes() { var instance = new Method_id_458(); int[] input = new int[] { 0, 0, 0, 0, 0 }; var result = instance.CountFractions(5, input); Assert.Equal(0m.ToString("N6"), result[0]); Assert.Equal(0m.ToString("N6"), result[1]); Assert.Equal(1m.ToString("N6"), result[2]); }
[Fact] public void TestSingleElementPositive() { var instance = new Method_id_458(); int[] input = new int[] { 5 }; var result = instance.CountFractions(1, input); Assert.Equal(1m.ToString("N6"), result[0]); Assert.Equal(0m.ToString("N6"), result[1]); Assert.Equal(0m.ToString("N6"), result[2]); }
[Fact] public void TestLengthSmallerThanArrayIgnoresRemainingElements() { var instance = new Method_id_458(); int[] input = new int[] { 1, -1, 0, 0, 0, 0 }; var result = instance.CountFractions(3, input); Assert.Equal(((decimal)1 / (decimal)3).ToString("N6"), result[0]); Assert.Equal(((decimal)1 / (decimal)3).ToString("N6"), result[1]); Assert.Equal(((decimal)1 / (decimal)3).ToString("N6"), result[2]); }
[Fact] public void TestZeroLengthThrowsDivideByZeroException() { var instance = new Method_id_458(); int[] input = new int[0]; Assert.Throws<DivideByZeroException>(() => instance.CountFractions(0, input)); }
[Fact] public void TestLengthGreaterThanArrayThrowsIndexOutOfRangeException() { var instance = new Method_id_458(); int[] input = new int[] { 1, 2 }; Assert.Throws<IndexOutOfRangeException>(() => instance.CountFractions(3, input)); }

    }
}
