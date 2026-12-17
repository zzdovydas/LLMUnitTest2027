using Xunit;

namespace focal.Tests
{
    public class Method_id_503Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNegativeOneReturnsEmptyArray() { var method = new Method_id_503(); var result = method.FindPrimesUpTo(-1); Assert.Empty(result); }
[Fact] void TestLessThanNegativeOneThrowsOverflowException() { var method = new Method_id_503(); Assert.Throws<System.OverflowException>(() => method.FindPrimesUpTo(-2)); }
[Fact] void TestZeroReturnsOnlyNonPrimeEntry() { var method = new Method_id_503(); var result = method.FindPrimesUpTo(0); Assert.Equal(new[] { false }, result); }
[Fact] void TestOneReturnsNoPrimeEntries() { var method = new Method_id_503(); var result = method.FindPrimesUpTo(1); Assert.Equal(new[] { false, false }, result); }
[Fact] void TestTwoReturnsTwoAsPrime() { var method = new Method_id_503(); var result = method.FindPrimesUpTo(2); Assert.Equal(new[] { false, false, true }, result); }
[Fact] void TestTenMarksAllCompositeEntries() { var method = new Method_id_503(); var result = method.FindPrimesUpTo(10); Assert.Equal(new[] { false, false, true, true, false, true, false, true, false, false, false }, result); }
[Fact] void TestSeventeenCoversPrimeAndCompositeSieveBranches() { var method = new Method_id_503(); var result = method.FindPrimesUpTo(17); Assert.Equal(new[] { false, false, true, true, false, true, false, true, false, false, false, true, false, true, false, false, false, true }, result); }
[Fact] void TestFourLeavesPerfectSquareEndpointMarked() { var method = new Method_id_503(); var result = method.FindPrimesUpTo(4); Assert.Equal(new[] { false, false, true, true, true }, result); }

    }
}
