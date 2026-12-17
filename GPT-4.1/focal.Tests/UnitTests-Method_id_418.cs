using Xunit;

namespace focal.Tests
{
    public class Method_id_418Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPartialPermutationReturnsOneWhenKIsZero() { Decimal n = 5; Decimal k = 0; Decimal modula = 100; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(1, result); }
[Fact] public void TestPartialPermutationWithModulaOneResultUnchanged() { Decimal n = 5; Decimal k = 3; Decimal modula = 1; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(60, result); }
[Fact] public void TestPartialPermutationWithModulaGreaterThanOneReturnsModuloResult() { Decimal n = 5; Decimal k = 3; Decimal modula = 4; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(0, result); }
[Fact] public void TestPartialPermutationWhereKEqualsNReturnsNFactorial() { Decimal n = 4; Decimal k = 4; Decimal modula = 1000; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(24, result); }
[Fact] public void TestPartialPermutationWithLargeNAndK() { Decimal n = 10; Decimal k = 3; Decimal modula = 200; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(20, result); }
[Fact] public void TestPartialPermutationWithModulaZeroBehavesAsNoModulo() { Decimal n = 5; Decimal k = 2; Decimal modula = 0; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(20, result); }
[Fact] public void TestPartialPermutationNLessThanKReturnsOne() { Decimal n = 2; Decimal k = 3; Decimal modula = 7; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(1, result); }
[Fact] public void TestPartialPermutationNegativeNOrKCalculatesCorrectly() { Decimal n = -3; Decimal k = 2; Decimal modula = 5; Decimal result = Method_id_418.PartialPermutation(n, k, modula); Assert.Equal(2, result); }

    }
}
