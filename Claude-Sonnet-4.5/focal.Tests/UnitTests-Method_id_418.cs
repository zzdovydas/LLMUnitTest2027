using Xunit;

namespace focal.Tests
{
    public class Method_id_418Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBasicPartialPermutationWithNoModula() { Decimal n = 5m; Decimal k = 3m; Decimal modula = 0m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(60m, result); }
[Fact] internal void TestPartialPermutationWithModula() { Decimal n = 10m; Decimal k = 3m; Decimal modula = 7m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(6m, result); }
[Fact] internal void TestPartialPermutationKEqualsOne() { Decimal n = 5m; Decimal k = 1m; Decimal modula = 0m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(5m, result); }
[Fact] internal void TestPartialPermutationKEqualsN() { Decimal n = 4m; Decimal k = 4m; Decimal modula = 0m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(24m, result); }
[Fact] internal void TestPartialPermutationWithModulaEqualsOne() { Decimal n = 5m; Decimal k = 3m; Decimal modula = 1m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(60m, result); }
[Fact] internal void TestPartialPermutationKEqualsZero() { Decimal n = 5m; Decimal k = 0m; Decimal modula = 0m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(1m, result); }
[Fact] internal void TestPartialPermutationWithLargeModula() { Decimal n = 6m; Decimal k = 2m; Decimal modula = 100m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(30m, result); }
[Fact] internal void TestPartialPermutationResultExceedsModula() { Decimal n = 10m; Decimal k = 5m; Decimal modula = 13m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(5m, result); }
[Fact] internal void TestPartialPermutationNEqualsOne() { Decimal n = 1m; Decimal k = 1m; Decimal modula = 0m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(1m, result); }
[Fact] internal void TestPartialPermutationWithModulaTwo() { Decimal n = 5m; Decimal k = 3m; Decimal modula = 2m; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(0m, result); }

    }
}
