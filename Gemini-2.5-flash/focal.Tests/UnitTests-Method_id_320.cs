using Xunit;

namespace focal.Tests
{
    public class Method_id_320Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsPerfectSquareReturnsFalseForNegativeNumber() { int number = -1; bool result = Method_id_320.IsPerfectSquare(number); Assert.False(result); }
[Fact] public void IsPerfectSquareReturnsTrueForZero() { int number = 0; bool result = Method_id_320.IsPerfectSquare(number); Assert.True(result); }
[Fact] public void IsPerfectSquareReturnsTrueForPerfectSquareOne() { int number = 1; bool result = Method_id_320.IsPerfectSquare(number); Assert.True(result); }
[Fact] public void IsPerfectSquareReturnsTrueForPerfectSquareFour() { int number = 4; bool result = Method_id_320.IsPerfectSquare(number); Assert.True(result); }
[Fact] public void IsPerfectSquareReturnsFalseForNonPerfectSquareTwo() { int number = 2; bool result = Method_id_320.IsPerfectSquare(number); Assert.False(result); }
[Fact] public void IsPerfectSquareReturnsFalseForNonPerfectSquareThree() { int number = 3; bool result = Method_id_320.IsPerfectSquare(number); Assert.False(result); }
[Fact] public void IsPerfectSquareReturnsFalseForIntMaxValue() { int number = 2147483647; bool result = Method_id_320.IsPerfectSquare(number); Assert.False(result); }

    }
}
