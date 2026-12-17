using Xunit;

namespace focal.Tests
{
    public class Method_id_348Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptySourceAndTargetReturnsZero() { string source = ""; string target = ""; int expected = 0; int actual = Method_id_348.Calculate(source, target); Assert.Equal(expected, actual); }
[Fact] public void TestEmptySourceReturnsTargetLength() { string source = ""; string target = "abc"; int expected = 3; int actual = Method_id_348.Calculate(source, target); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyTargetReturnsSourceLength() { string source = "abc"; string target = ""; int expected = 3; int actual = Method_id_348.Calculate(source, target); Assert.Equal(expected, actual); }
[Fact] public void TestIdenticalStringsReturnsZero() { string source = "kitten"; string target = "kitten"; int expected = 0; int actual = Method_id_348.Calculate(source, target); Assert.Equal(expected, actual); }
[Fact] public void TestOneDeletionReturnsOne() { string source = "kitten"; string target = "kiten"; int expected = 1; int actual = Method_id_348.Calculate(source, target); Assert.Equal(expected, actual); }
[Fact] public void TestOneInsertionReturnsOne() { string source = "kiten"; string target = "kitten"; int expected = 1; int actual = Method_id_348.Calculate(source, target); Assert.Equal(expected, actual); }
[Fact] public void TestOneSubstitutionReturnsOne() { string source = "kitten"; string target = "sitten"; int expected = 1; int actual = Method_id_348.Calculate(source, target); Assert.Equal(expected, actual); }
[Fact] public void TestMixedOperationsReturnsCorrectDistance() { string source = "kitten"; string target = "sitting"; int expected = 3; int actual = Method_id_348.Calculate(source, target); Assert.Equal(expected, actual); }
[Fact] public void TestCaseSensitivityReturnsOne() { string source = "kitten"; string target = "Kitten"; int expected = 1; int actual = Method_id_348.Calculate(source, target); Assert.Equal(expected, actual); }
[Fact] public void TestLongStringsWithSomeDifferences() { string source = "algorithm"; string target = "altruistic"; int expected = 6; int actual = Method_id_348.Calculate(source, target); Assert.Equal(expected, actual); }

    }
}
