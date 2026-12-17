using Xunit;

namespace focal.Tests
{
    public class Method_id_432Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleQueryReturnsExpectedMax() { int N = 5; int M = 1; int[,] A = new int[,] { { 1, 3, 100 } }; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(100, result); }
[Fact] public void TestMultipleOverlappingQueriesReturnsExpectedMax() { int N = 5; int M = 3; int[,] A = new int[,] { { 1, 3, 100 }, { 2, 5, 100 }, { 3, 4, 100 } }; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(200, result); }
[Fact] public void TestZeroQueriesReturnsZero() { int N = 3; int M = 0; int[,] A = new int[0, 3]; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(0, result); }
[Fact] public void TestNegativeValuesReturnsZeroOrNegative() { int N = 4; int M = 2; int[,] A = new int[,] { { 1, 4, -50 }, { 2, 3, 20 } }; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(0, result); }
[Fact] public void TestNegativeValuesAllNegativeMax() { int N = 2; int M = 1; int[,] A = new int[,] { { 1, 3, -50 } }; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(-50, result); }
[Fact] public void TestSmallestArraySizeReturnsExpectedMax() { int N = 1; int M = 1; int[,] A = new int[,] { { 1, 2, 5 } }; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(5, result); }
[Fact] public void TestZeroElementsThrowsIndexOutOfRangeException() { int N = 0; int M = 0; int[,] A = new int[0, 3]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_432.GetHighestValueFromArray(N, M, A)); }

    }
}
