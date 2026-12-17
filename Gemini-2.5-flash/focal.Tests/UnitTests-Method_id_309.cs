using Xunit;

namespace focal.Tests
{
    public class Method_id_309Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsPerfectNumberThrowsArgumentExceptionForNegativeNumber() { int number = -1; Assert.Throws<ArgumentException>(() => Method_id_309.IsPerfectNumber(number)); }
[Fact] public void IsPerfectNumberReturnsTrueForPerfectNumberSix() { int number = 6; bool result = Method_id_309.IsPerfectNumber(number); Assert.True(result); }
[Fact] public void IsPerfectNumberReturnsTrueForPerfectNumberTwentyEight() { int number = 28; bool result = Method_id_309.IsPerfectNumber(number); Assert.True(result); }
[Fact] public void IsPerfectNumberReturnsFalseForNonPerfectNumberPrime() { int number = 7; bool result = Method_id_309.IsPerfectNumber(number); Assert.False(result); }
[Fact] public void IsPerfectNumberReturnsFalseForNonPerfectNumberDeficient() { int number = 4; bool result = Method_id_309.IsPerfectNumber(number); Assert.False(result); }
[Fact] public void IsPerfectNumberReturnsFalseForNonPerfectNumberAbundant() { int number = 12; bool result = Method_id_309.IsPerfectNumber(number); Assert.False(result); }
[Fact] public void IsPerfectNumberReturnsFalseForOne() { int number = 1; bool result = Method_id_309.IsPerfectNumber(number); Assert.False(result); }
[Fact] public void IsPerfectNumberReturnsTrueForZero() { int number = 0; bool result = Method_id_309.IsPerfectNumber(number); Assert.True(result); }

    }
}
