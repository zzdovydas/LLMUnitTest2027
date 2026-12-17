using Xunit;

namespace focal.Tests
{
    public class Method_id_363Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRightEqualsNInitiallyReturnsRight() { string concatStr = "abc"; int n = 3; int left = 0; int right = 3; int expected = 3; int actual = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestRightGreaterThanNInitiallyReturnsRight() { string concatStr = "abc"; int n = 3; int left = 0; int right = 5; int expected = 5; int actual = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestNoMatchAtStartReturnsInitialRight() { string concatStr = "abacaba"; int n = 7; int left = 1; int right = 2; int expected = 2; int actual = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestMatchesThenMismatchReturnsCorrectRight() { string concatStr = "abcabx"; int n = 6; int left = 3; int right = 3; int expected = 5; int actual = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestAllMatchesUntilEndOfNReturnsN() { string concatStr = "aaaaa"; int n = 5; int left = 0; int right = 0; int expected = 5; int actual = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyStringNZeroReturnsZero() { string concatStr = ""; int n = 0; int left = 0; int right = 0; int expected = 0; int actual = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestSingleCharacterStringReturnsN() { string concatStr = "a"; int n = 1; int left = 0; int right = 0; int expected = 1; int actual = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(expected, actual); }
[Fact] public void TestPartialMatchThenMismatchReturnsCorrectRight() { string concatStr = "abababc"; int n = 7; int left = 2; int right = 2; int expected = 6; int actual = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(expected, actual); }

    }
}
