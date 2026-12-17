using Xunit;

namespace focal.Tests
{
    public class Method_id_297Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullInputReturnsNa() { var input = (string)null; var actual = Method_id_297.FindMaxOccurrencesOp(input); Assert.Equal("N/A", actual); }
[Fact] void TestEmptyInputReturnsNa() { var input = string.Empty; var actual = Method_id_297.FindMaxOccurrencesOp(input); Assert.Equal("N/A", actual); }
[Fact] void TestOnlySpacesThrowsInvalidOperationException() { var input = "   "; Assert.Throws<InvalidOperationException>(() => Method_id_297.FindMaxOccurrencesOp(input)); }
[Fact] void TestSingleCharacterReturnsCharacterAndCount() { var input = "x"; var actual = Method_id_297.FindMaxOccurrencesOp(input); Assert.Equal("x (1)", actual); }
[Fact] void TestRepeatedCharacterAndSpacesReturnsMaximum() { var input = "a a"; var actual = Method_id_297.FindMaxOccurrencesOp(input); Assert.Equal("a (2)", actual); }
[Fact] void TestUnequalOccurrencesReturnsOnlyMaximumCharacter() { var input = "aab"; var actual = Method_id_297.FindMaxOccurrencesOp(input); Assert.Equal("a (2)", actual); }
[Fact] void TestTiedMaximumOccurrencesReturnsAllMaximumCharacters() { var input = "aabb"; var actual = Method_id_297.FindMaxOccurrencesOp(input); Assert.True(actual == "a b (2)" || actual == "b a (2)"); }
[Fact] void TestTabsAreCountedAsCharacters() { var input = "\t\t"; var actual = Method_id_297.FindMaxOccurrencesOp(input); Assert.Equal("\t (2)", actual); }

    }
}
