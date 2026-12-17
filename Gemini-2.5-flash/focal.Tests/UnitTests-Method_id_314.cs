using Xunit;

namespace focal.Tests
{
    public class Method_id_314Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindWinnerThrowsArgumentExceptionWhenKIsZero() { long n = 5; long k = 0; Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(n, k)); }
[Fact] public void FindWinnerThrowsArgumentExceptionWhenKIsNegative() { long n = 5; long k = -1; Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(n, k)); }
[Fact] public void FindWinnerThrowsArgumentExceptionWhenKIsGreaterThanN() { long n = 5; long k = 6; Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(n, k)); }
[Fact] public void FindWinnerReturnsOneForNIsOneAndKIsOne() { long n = 1; long k = 1; long result = Method_id_314.FindWinner(n, k); Assert.Equal(1, result); }
[Fact] public void FindWinnerReturnsTwoForNIsTwoAndKIsOne() { long n = 2; long k = 1; long result = Method_id_314.FindWinner(n, k); Assert.Equal(2, result); }
[Fact] public void FindWinnerReturnsOneForNIsTwoAndKIsTwo() { long n = 2; long k = 2; long result = Method_id_314.FindWinner(n, k); Assert.Equal(1, result); }
[Fact] public void FindWinnerReturnsThreeForNIsThreeAndKIsTwo() { long n = 3; long k = 2; long result = Method_id_314.FindWinner(n, k); Assert.Equal(3, result); }
[Fact] public void FindWinnerReturnsFourForNIsFiveAndKIsThree() { long n = 5; long k = 3; long result = Method_id_314.FindWinner(n, k); Assert.Equal(4, result); }
[Fact] public void FindWinnerReturnsFiveForNIsTenAndKIsTwo() { long n = 10; long k = 2; long result = Method_id_314.FindWinner(n, k); Assert.Equal(5, result); }
[Fact] public void FindWinnerReturnsFourForNIsSevenAndKIsThree() { long n = 7; long k = 3; long result = Method_id_314.FindWinner(n, k); Assert.Equal(4, result); }
[Fact] public void FindWinnerReturnsNWhenKIsOneForLargeN() { long n = 1000; long k = 1; long result = Method_id_314.FindWinner(n, k); Assert.Equal(n, result); }

    }
}
