using Xunit;

namespace focal.Tests
{
    public class Method_id_398Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBasicCaseWithM1K0N0() { int m = 1; int k = 0; int n = 0; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(1, result); }
[Fact] internal void TestBasicCaseWithM0K0N0() { int m = 0; int k = 0; int n = 0; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(0, result); }
[Fact] internal void TestSingleIterationWithM1K0N1() { int m = 1; int k = 0; int n = 1; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(1, result); }
[Fact] internal void TestSingleIterationWithM1K1N1() { int m = 1; int k = 1; int n = 1; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(0, result); }
[Fact] internal void TestSingleIterationWithM0K0N1() { int m = 0; int k = 0; int n = 1; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(0, result); }
[Fact] internal void TestSingleIterationWithM0K1N1() { int m = 0; int k = 1; int n = 1; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(1, result); }
[Fact] internal void TestMultipleIterationsWithM1K0N2() { int m = 1; int k = 0; int n = 2; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(1, result); }
[Fact] internal void TestMultipleIterationsWithM1K3N2() { int m = 1; int k = 3; int n = 2; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(1, result); }
[Fact] internal void TestMultipleIterationsWithM2K2N2() { int m = 2; int k = 2; int n = 2; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(0, result); }
[Fact] internal void TestMultipleIterationsWithM3K5N2() { int m = 3; int k = 5; int n = 2; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(0, result); }
[Fact] internal void TestLargerNumberWithM5K4N3() { int m = 5; int k = 4; int n = 3; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(0, result); }
[Fact] internal void TestWithM7K10N2() { int m = 7; int k = 10; int n = 2; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(1, result); }
[Fact] internal void TestZeroIterationsLargerM() { int m = 15; int k = 2; int n = 0; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(1, result); }
[Fact] internal void TestBothBranchesInLoop() { int m = 2; int k = 0; int n = 1; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(0, result); }

    }
}
