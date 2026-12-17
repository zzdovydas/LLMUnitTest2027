using Xunit;

namespace focal.Tests
{
    public class Method_id_305Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GenerateFibReturnsOneForZero() { Method_id_305 instance = new Method_id_305(); int expected = 1; int actual = instance.GenerateFib(0); Assert.Equal(expected, actual); }
[Fact] public void GenerateFibReturnsOneForOne() { Method_id_305 instance = new Method_id_305(); int expected = 1; int actual = instance.GenerateFib(1); Assert.Equal(expected, actual); }
[Fact] public void GenerateFibReturnsTwoForTwo() { Method_id_305 instance = new Method_id_305(); int expected = 2; int actual = instance.GenerateFib(2); Assert.Equal(expected, actual); }
[Fact] public void GenerateFibReturnsThreeForThree() { Method_id_305 instance = new Method_id_305(); int expected = 3; int actual = instance.GenerateFib(3); Assert.Equal(expected, actual); }
[Fact] public void GenerateFibReturnsFiveForFour() { Method_id_305 instance = new Method_id_305(); int expected = 5; int actual = instance.GenerateFib(4); Assert.Equal(expected, actual); }
[Fact] public void GenerateFibReturnsEightForFive() { Method_id_305 instance = new Method_id_305(); int expected = 8; int actual = instance.GenerateFib(5); Assert.Equal(expected, actual); }

    }
}
