using Xunit;

namespace focal.Tests
{
    public class Method_id_398Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestM1K0N0Returns1() { Arrange: int m = 1; int k = 0; int n = 0; int expected = 1; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestM2K0N0Returns1() { Arrange: int m = 2; int k = 0; int n = 0; int expected = 1; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestM2K1N0Returns0() { Arrange: int m = 2; int k = 1; int n = 0; int expected = 0; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestM0K0N0Returns0() { Arrange: int m = 0; int k = 0; int n = 0; int expected = 0; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestM1K0N1Returns1() { Arrange: int m = 1; int k = 0; int n = 1; int expected = 1; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestM1K1N1Returns0() { Arrange: int m = 1; int k = 1; int n = 1; int expected = 0; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestM2K0N1Returns1() { Arrange: int m = 2; int k = 0; int n = 1; int expected = 1; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestM2K3N1Returns1() { Arrange: int m = 2; int k = 3; int n = 1; int expected = 1; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestM0K1N1Returns1() { Arrange: int m = 0; int k = 1; int n = 1; int expected = 1; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestM1K0N2Returns1() { Arrange: int m = 1; int k = 0; int n = 2; int expected = 1; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestM1K3N2Returns1() { Arrange: int m = 1; int k = 3; int n = 2; int expected = 1; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestM2K15N3Returns1() { Arrange: int m = 2; int k = 15; int n = 3; int expected = 1; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestKNegativeThrowsArgumentOutOfRangeException() { Arrange: int m = 1; int k = -1; int n = 0; ActAssert: Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_398.FindCharacterBinary(m, k, n)); }
[Fact] public void TestKEqualToLengthThrowsArgumentOutOfRangeException() { Arrange: int m = 1; int k = 1; int n = 0; ActAssert: Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_398.FindCharacterBinary(m, k, n)); }
[Fact] public void TestKGreaterThanLengthThrowsArgumentOutOfRangeException() { Arrange: int m = 1; int k = 2; int n = 0; ActAssert: Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_398.FindCharacterBinary(m, k, n)); }
[Fact] public void TestKOutOfBoundsAfterIterationThrowsArgumentOutOfRangeException() { Arrange: int m = 1; int k = 2; int n = 1; ActAssert: Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_398.FindCharacterBinary(m, k, n)); }
[Fact] public void TestIntMaxValueK0N0Returns1() { Arrange: int m = int.MaxValue; int k = 0; int n = 0; int expected = 1; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestIntMinValueK0N0Returns1() { Arrange: int m = int.MinValue; int k = 0; int n = 0; int expected = 1; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestIntMinValueK31N0Returns0() { Arrange: int m = int.MinValue; int k = 31; int n = 0; int expected = 0; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestM1K0N3Returns1() { Arrange: int m = 1; int k = 0; int n = 3; int expected = 1; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }
[Fact] public void TestM1K7N3Returns0() { Arrange: int m = 1; int k = 7; int n = 3; int expected = 0; Act: int actual = Method_id_398.FindCharacterBinary(m, k, n); Assert: Assert.Equal(expected, actual); }

    }
}
