using Xunit;

namespace focal.Tests
{
    public class Method_id_458Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestArrayIsNullThrowsNullReferenceException() { Method_id_458 instance = new Method_id_458(); int length = 5; int[] A = null; Assert.Throws<NullReferenceException>(() => instance.CountFractions(length, A)); }
[Fact] public void TestLengthIsZeroThrowsDivideByZeroException() { Method_id_458 instance = new Method_id_458(); int length = 0; int[] A = new int[] {}; Assert.Throws<DivideByZeroException>(() => instance.CountFractions(length, A)); }
[Fact] public void TestAllPositivesReturnsCorrectFractions() { Method_id_458 instance = new Method_id_458(); int length = 3; int[] A = new int[] {1, 2, 3}; string[] result = instance.CountFractions(length, A); Assert.Equal("1.000000", result[0]); Assert.Equal("0.000000", result[1]); Assert.Equal("0.000000", result[2]); }
[Fact] public void TestAllNegativesReturnsCorrectFractions() { Method_id_458 instance = new Method_id_458(); int length = 3; int[] A = new int[] {-1, -2, -3}; string[] result = instance.CountFractions(length, A); Assert.Equal("0.000000", result[0]); Assert.Equal("1.000000", result[1]); Assert.Equal("0.000000", result[2]); }
[Fact] public void TestAllZeroesReturnsCorrectFractions() { Method_id_458 instance = new Method_id_458(); int length = 3; int[] A = new int[] {0, 0, 0}; string[] result = instance.CountFractions(length, A); Assert.Equal("0.000000", result[0]); Assert.Equal("0.000000", result[1]); Assert.Equal("1.000000", result[2]); }
[Fact] public void TestMixedNumbersReturnsCorrectFractions() { Method_id_458 instance = new Method_id_458(); int length = 5; int[] A = new int[] {1, -1, 0, 2, -2}; string[] result = instance.CountFractions(length, A); Assert.Equal("0.400000", result[0]); Assert.Equal("0.400000", result[1]); Assert.Equal("0.200000", result[2]); }
[Fact] public void TestSinglePositiveReturnsCorrectFractions() { Method_id_458 instance = new Method_id_458(); int length = 1; int[] A = new int[] {5}; string[] result = instance.CountFractions(length, A); Assert.Equal("1.000000", result[0]); Assert.Equal("0.000000", result[1]); Assert.Equal("0.000000", result[2]); }
[Fact] public void TestSingleNegativeReturnsCorrectFractions() { Method_id_458 instance = new Method_id_458(); int length = 1; int[] A = new int[] {-5}; string[] result = instance.CountFractions(length, A); Assert.Equal("0.000000", result[0]); Assert.Equal("1.000000", result[1]); Assert.Equal("0.000000", result[2]); }
[Fact] public void TestSingleZeroReturnsCorrectFractions() { Method_id_458 instance = new Method_id_458(); int length = 1; int[] A = new int[] {0}; string[] result = instance.CountFractions(length, A); Assert.Equal("0.000000", result[0]); Assert.Equal("0.000000", result[1]); Assert.Equal("1.000000", result[2]); }

    }
}
