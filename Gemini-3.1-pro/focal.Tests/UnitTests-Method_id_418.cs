using Xunit;

namespace focal.Tests
{
    public class Method_id_418Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPartialPermutationNoModulaReturnsCorrectValue() { Decimal n = 5m; Decimal k = 2m; Decimal modula = 0m; Decimal expected = 20m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(expected, result); }
[Fact] public void TestPartialPermutationWithModulaReturnsCorrectValue() { Decimal n = 5m; Decimal k = 3m; Decimal modula = 7m; Decimal expected = 4m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(expected, result); }
[Fact] public void TestPartialPermutationZeroKReturnsOne() { Decimal n = 10m; Decimal k = 0m; Decimal modula = 3m; Decimal expected = 1m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(expected, result); }
[Fact] public void TestPartialPermutationKOneReturnsN() { Decimal n = 8m; Decimal k = 1m; Decimal modula = 10m; Decimal expected = 8m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(expected, result); }
[Fact] public void TestPartialPermutationModulaOneReturnsUnmodifiedResult() { Decimal n = 5m; Decimal k = 2m; Decimal modula = 1m; Decimal expected = 20m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(expected, result); }
[Fact] public void TestPartialPermutationNegativeModulaReturnsUnmodifiedResult() { Decimal n = 4m; Decimal k = 2m; Decimal modula = -5m; Decimal expected = 12m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(expected, result); }

    }
}
