using Xunit;

namespace focal.Tests
{
    public class Method_id_423Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUpperCaseAReturnsT() { char input = 'A'; char expected = 'T'; char result = Method_id_423.Flip(input); Assert.Equal(expected, result); }
[Fact] public void TestUpperCaseTReturnsA() { char input = 'T'; char expected = 'A'; char result = Method_id_423.Flip(input); Assert.Equal(expected, result); }
[Fact] public void TestUpperCaseGReturnsC() { char input = 'G'; char expected = 'C'; char result = Method_id_423.Flip(input); Assert.Equal(expected, result); }
[Fact] public void TestUpperCaseCReturnsG() { char input = 'C'; char expected = 'G'; char result = Method_id_423.Flip(input); Assert.Equal(expected, result); }
[Fact] public void TestLowerCaseAReturnsT() { char input = 'a'; char expected = 'T'; char result = Method_id_423.Flip(input); Assert.Equal(expected, result); }
[Fact] public void TestLowerCaseTReturnsA() { char input = 't'; char expected = 'A'; char result = Method_id_423.Flip(input); Assert.Equal(expected, result); }
[Fact] public void TestLowerCaseGReturnsC() { char input = 'g'; char expected = 'C'; char result = Method_id_423.Flip(input); Assert.Equal(expected, result); }
[Fact] public void TestLowerCaseCReturnsG() { char input = 'c'; char expected = 'G'; char result = Method_id_423.Flip(input); Assert.Equal(expected, result); }
[Fact] public void TestInvalidCharThrowsArgumentOutOfRangeException() { char input = 'X'; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_423.Flip(input)); }

    }
}
