using Xunit;

namespace focal.Tests
{
    public class Method_id_398Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFindCharacterBinaryWithM5N1K2ReturnsZero() { int m = 5; int k = 2; int n = 1; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(0, result); }
[Fact] public void TestFindCharacterBinaryWithM5N0K0ReturnsOne() { int m = 5; int k = 0; int n = 0; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(1, result); }
[Fact] public void TestFindCharacterBinaryWithM2N2K3ReturnsOne() { int m = 2; int k = 3; int n = 2; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(1, result); }
[Fact] public void TestFindCharacterBinaryWithM0N1K1ReturnsOne() { int m = 0; int k = 1; int n = 1; int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(1, result); }
[Fact] public void TestFindCharacterBinaryThrowsArgumentOutOfRangeExceptionForInvalidK() { int m = 5; int k = 10; int n = 0; Assert.Throws<System.ArgumentOutOfRangeException>(() => Method_id_398.FindCharacterBinary(m, k, n)); }

    }
}
