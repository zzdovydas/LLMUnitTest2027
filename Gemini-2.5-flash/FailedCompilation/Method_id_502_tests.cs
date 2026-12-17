using Xunit;

namespace focal.Tests
{
    public class Method_id_502Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MultiplyPositiveNumbersOddY(){  var instance = new Method_id_502();  int x = 5;  int y = 3;  int expected = 15;  int actual = instance.Multiply(x, y);  Assert.Equal(expected, actual);}
[Fact] public void MultiplyPositiveNumbersEvenY(){  var instance = new Method_id_502();  int x = 5;  int y = 4;  int expected = 20;  int actual = instance.Multiply(x, y);  Assert.Equal(expected, actual);}
[Fact] public void MultiplyByZeroYReturnsZero(){  var instance = new Method_id_502();  int x = 10;  int y = 0;  int expected = 0;  int actual = instance.Multiply(x, y);  Assert.Equal(expected, actual);}
[Fact] public void MultiplyZeroXByPositiveYReturnsZero(){  var instance = new Method_id_502();  int x = 0;  int y = 10;  int expected = 0;  int actual = instance.Multiply(x, y);  Assert.Equal(expected, actual);}
[Fact] public void MultiplyZeroByZeroReturnsZero(){  var instance = new Method_id_502();  int x = 0;  int y = 0;  int expected = 0;  int actual = instance.Multiply(x, y);  Assert.Equal(expected, actual);}
[Fact] public void MultiplyNegativeXPositiveY(){  var instance = new Method_id_502();  int x = -5;  int y = 3;  int expected = -15;  int actual = instance.Multiply(x, y);  Assert.Equal(expected, actual);}
[Fact] public void MultiplyPositiveXNegativeYReturnsZeroDueToLoopCondition(){  var instance = new Method_id_502();  int x = 5;  int y = -3;  int expected = 0;  int actual = instance.Multiply(x, y);  Assert.Equal(expected, actual);}
[Fact] public void MultiplyNegativeXNegativeYReturnsZeroDueToLoopCondition(){  var instance = new Method_id_502();  int x = -5;  int y = -3;  int expected = 0;  int actual = instance.Multiply(x, y);  Assert.Equal(expected, actual);}
[Fact] public void MultiplyOneByOne(){  var instance = new Method_id_502();  int x = 1;  int y = 1;  int expected = 1;  int actual = instance.Multiply(x, y);  Assert.Equal(expected, actual);}
[Fact] public void MultiplyOneByPositiveY(){  var instance = new Method_id_502();  int x = 1;  int y = 10;  int expected = 10;  int actual = instance.Multiply(x, y);  Assert.Equal(expected, actual);}
[Fact] public void MultiplyPositiveXByOne(){  var instance = new Method_id_502();  int x = 10;  int y = 1;  int expected = 10;  int actual = instance.Multiply(x, y);  Assert.Equal(expected, actual);}
[Fact] public void MultiplyLargePositiveNumbersNoOverflow(){  var instance = new Method_id_502();  int x = 50000;  int y = 40000;  int expected = 2000000000;  int actual = instance.Multiply(x, y);  Assert.Equal(expected, actual);}
[Fact] public void MultiplyLargePositiveNumbersWithOverflow(){  var instance = new Method_id_502();  int x = 40000;  int y = 60000;  int expected = (int)(40000L * 60000L);  int actual = instance.Multiply(x, y);  Assert.Equal(expected, actual);}

    }
}
