using Xunit;

namespace focal.Tests
{
    public class Method_id_432Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleRangeCoversFirstElement() { int N = 5; int M = 1; int[,] ops = new int[,] { {1, 2, 10} }; int result = Method_id_432.GetHighestValueFromArray(N, M, ops); Assert.Equal(10, result); }
[Fact] public void TestMultipleNonOverlappingRanges() { int N = 5; int M = 2; int[,] ops = new int[,] { {1, 2, 10}, {3, 4, 5} }; int result = Method_id_432.GetHighestValueFromArray(N, M, ops); Assert.Equal(10, result); }
[Fact] public void TestOverlappingRanges() { int N = 5; int M = 2; int[,] ops = new int[,] { {1, 4, 5}, {2, 3, 7} }; int result = Method_id_432.GetHighestValueFromArray(N, M, ops); Assert.Equal(12, result); }
[Fact] public void TestAllZeroAdditions() { int N = 5; int M = 2; int[,] ops = new int[,] { {1, 4, 0}, {2, 3, 0} }; int result = Method_id_432.GetHighestValueFromArray(N, M, ops); Assert.Equal(0, result); }
[Fact] public void TestSingleFullRange() { int N = 5; int M = 1; int[,] ops = new int[,] { {1, 5, 3} }; int result = Method_id_432.GetHighestValueFromArray(N, M, ops); Assert.Equal(3, result); }
[Fact] public void TestNoOperationsReturnsZero() { int N = 4; int M = 0; int[,] ops = new int[0, 3]; int result = Method_id_432.GetHighestValueFromArray(N, M, ops); Assert.Equal(0, result); }
[Fact] public void TestNegativeAdditions() { int N = 5; int M = 2; int[,] ops = new int[,] { {1, 3, -3}, {3, 5, -7} }; int result = Method_id_432.GetHighestValueFromArray(N, M, ops); Assert.Equal(0, result); }

    }
}
