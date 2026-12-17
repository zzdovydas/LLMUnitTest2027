using Xunit;

namespace focal.Tests
{
    public class Method_id_418Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPermutationTypicalValuesNoModula() { Decimal n = 5m; Decimal k = 2m; Decimal modula = 0m; Decimal expected = 20m; Decimal actual = Method_id_418.PartialPermutation(n, k, modula); Xunit.Assert.Equal(expected, actual); }
[Fact] public void TestPermutationTypicalValuesWithModula() { Decimal n = 5m; Decimal k = 3m; Decimal modula = 7m; Decimal expected = 4m; Decimal actual = Method_id_418.PartialPermutation(n, k, modula); Xunit.Assert.Equal(expected, actual); }
[Fact] public void TestKEqualsZero() { Decimal n = 5m; Decimal k = 0m; Decimal modula = 10m; Decimal expected = 1m; Decimal actual = Method_id_418.PartialPermutation(n, k, modula); Xunit.Assert.Equal(expected, actual); }
[Fact] public void TestKEqualsN() { Decimal n = 3m; Decimal k = 3m; Decimal modula = 0m; Decimal expected = 6m; Decimal actual = Method_id_418.PartialPermutation(n, k, modula); Xunit.Assert.Equal(expected, actual); }
[Fact] public void TestKEqualsNWithModula() { Decimal n = 3m; Decimal k = 3m; Decimal modula = 5m; Decimal expected = 1m; Decimal actual = Method_id_418.PartialPermutation(n, k, modula); Xunit.Assert.Equal(expected, actual); }
[Fact] public void TestNLessThanKCausesZeroResult() { Decimal n = 2m; Decimal k = 3m; Decimal modula = 0m; Decimal expected = 0m; Decimal actual = Method_id_418.PartialPermutation(n, k, modula); Xunit.Assert.Equal(expected, actual); }
[Fact] public void TestNLessThanKCausesZeroResultWithModula() { Decimal n = 2m; Decimal k = 3m; Decimal modula = 5m; Decimal expected = 0m; Decimal actual = Method_id_418.PartialPermutation(n, k, modula); Xunit.Assert.Equal(expected, actual); }
[Fact] public void TestNZeroKZero() { Decimal n = 0m; Decimal k = 0m; Decimal modula = 0m; Decimal expected = 1m; Decimal actual = Method_id_418.PartialPermutation(n, k, modula); Xunit.Assert.Equal(expected, actual); }
[Fact] public void TestLargeNumbersNoModula() { Decimal n = 10m; Decimal k = 5m; Decimal modula = 0m; Decimal expected = 30240m; Decimal actual = Method_id_418.PartialPermutation(n, k, modula); Xunit.Assert.Equal(expected, actual); }
[Fact] public void TestLargeNumbersWithModula() { Decimal n = 10m; Decimal k = 5m; Decimal modula = 1000m; Decimal expected = 240m; Decimal actual = Method_id_418.PartialPermutation(n, k, modula); Xunit.Assert.Equal(expected, actual); }
[Fact] public void TestModulaOneIsSkipped() { Decimal n = 5m; Decimal k = 2m; Decimal modula = 1m; Decimal expected = 20m; Decimal actual = Method_id_418.PartialPermutation(n, k, modula); Xunit.Assert.Equal(expected, actual); }
[Fact] public void TestNegativeNCalculatesProduct() { Decimal n = -5m; Decimal k = 2m; Decimal modula = 0m; Decimal expected = 30m; Decimal actual = Method_id_418.PartialPermutation(n, k, modula); Xunit.Assert.Equal(expected, actual); }
[Fact] public void TestNegativeKResultsInOne() { Decimal n = 5m; Decimal k = -1m; Decimal modula = 0m; Decimal expected = 1m; Decimal actual = Method_id_418.PartialPermutation(n, k, modula); Xunit.Assert.Equal(expected, actual); }
[Fact] public void TestNegativeNAndKResultsInOne() { Decimal n = -5m; Decimal k = -2m; Decimal modula = 0m; Decimal expected = 1m; Decimal actual = Method_id_418.PartialPermutation(n, k, modula); Xunit.Assert.Equal(expected, actual); }

    }
}
