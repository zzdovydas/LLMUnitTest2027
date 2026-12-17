using Xunit;

namespace focal.Tests
{
    public class Method_id_458Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CountFractionsAllPositivesReturnsCorrectFractions() { var obj = new Method_id_458(); int[] A = new int[] { 1, 2, 3 }; string[] expected = new string[] { (3m / 3m).ToString("N6"), (0m / 3m).ToString("N6"), (0m / 3m).ToString("N6") }; string[] result = obj.CountFractions(3, A); Assert.Equal(expected, result); }
[Fact] public void CountFractionsAllNegativesReturnsCorrectFractions() { var obj = new Method_id_458(); int[] A = new int[] { -1, -2, -3 }; string[] expected = new string[] { (0m / 3m).ToString("N6"), (3m / 3m).ToString("N6"), (0m / 3m).ToString("N6") }; string[] result = obj.CountFractions(3, A); Assert.Equal(expected, result); }
[Fact] public void CountFractionsAllZeroesReturnsCorrectFractions() { var obj = new Method_id_458(); int[] A = new int[] { 0, 0, 0, 0 }; string[] expected = new string[] { (0m / 4m).ToString("N6"), (0m / 4m).ToString("N6"), (4m / 4m).ToString("N6") }; string[] result = obj.CountFractions(4, A); Assert.Equal(expected, result); }
[Fact] public void CountFractionsMixedNumbersReturnsCorrectFractions() { var obj = new Method_id_458(); int[] A = new int[] { -4, 3, -9, 0, 4, 1 }; string[] expected = new string[] { (3m / 6m).ToString("N6"), (2m / 6m).ToString("N6"), (1m / 6m).ToString("N6") }; string[] result = obj.CountFractions(6, A); Assert.Equal(expected, result); }
[Fact] public void CountFractionsZeroLengthThrowsDivideByZeroException() { var obj = new Method_id_458(); int[] A = new int[0]; Assert.Throws<System.DivideByZeroException>(() => obj.CountFractions(0, A)); }

    }
}
