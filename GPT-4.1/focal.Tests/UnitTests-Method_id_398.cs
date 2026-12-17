using Xunit;

namespace focal.Tests
{
    public class Method_id_398Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNoIterationsReturnsCorrectCharacter() { int m = 5; int k = 1; int n = 0; var expectedBinary = Convert.ToString(m, 2); int expected = int.Parse(expectedBinary.Substring(k, 1)); int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(expected, result); }
[Fact] public void TestSingleIterationReturnsCorrectCharacter() { int m = 2; int k = 2; int n = 1; var binary = Convert.ToString(m, 2); string iteration = ""; foreach (var c in binary) { iteration += c == '0' ? "01" : "10"; } int expected = int.Parse(iteration.Substring(k, 1)); int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(expected, result); }
[Fact] public void TestMultipleIterationsReturnsCorrectCharacter() { int m = 3; int k = 3; int n = 2; var resultStr = Convert.ToString(m, 2); for (var i = 0; i < n; i++) { string iteration = ""; foreach (var c in resultStr) { iteration += c == '0' ? "01" : "10"; } resultStr = iteration; } int expected = int.Parse(resultStr.Substring(k, 1)); int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(expected, result); }
[Fact] public void TestKZeroReturnsFirstCharacter() { int m = 7; int k = 0; int n = 1; var binary = Convert.ToString(m, 2); string iteration = ""; foreach (var c in binary) { iteration += c == '0' ? "01" : "10"; } int expected = int.Parse(iteration.Substring(k, 1)); int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(expected, result); }
[Fact] public void TestMinimumInputValues() { int m = 0; int k = 0; int n = 0; var expectedBinary = Convert.ToString(m, 2); int expected = int.Parse(expectedBinary.Substring(k, 1)); int result = Method_id_398.FindCharacterBinary(m, k, n); Assert.Equal(expected, result); }
[Fact] public void TestThrowsArgumentOutOfRangeWhenKIsTooLarge() { int m = 1; int n = 0; int k = Convert.ToString(m, 2).Length; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_398.FindCharacterBinary(m, k, n)); }

    }
}
