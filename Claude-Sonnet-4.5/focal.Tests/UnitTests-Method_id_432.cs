using Xunit;

namespace focal.Tests
{
    public class Method_id_432Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSingleElementArrayWithOneOperation() { int N = 1; int M = 1; int[,] A = new int[,] {{1, 1, 5}}; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(0, result); }
[Fact] internal void TestBasicOperationWithSingleRange() { int N = 5; int M = 1; int[,] A = new int[,] {{1, 4, 10}}; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(10, result); }
[Fact] internal void TestMultipleOperationsOnSameRange() { int N = 5; int M = 2; int[,] A = new int[,] {{1, 3, 5}, {2, 4, 10}}; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(15, result); }
[Fact] internal void TestMultipleNonOverlappingOperations() { int N = 10; int M = 3; int[,] A = new int[,] {{1, 3, 10}, {5, 7, 20}, {8, 10, 15}}; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(20, result); }
[Fact] internal void TestAllElementsAffectedEqually() { int N = 3; int M = 1; int[,] A = new int[,] {{1, 3, 7}}; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(7, result); }
[Fact] internal void TestNoOperations() { int N = 5; int M = 0; int[,] A = new int[0, 3]; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(0, result); }
[Fact] internal void TestMaxValueAtFirstPosition() { int N = 5; int M = 2; int[,] A = new int[,] {{1, 2, 100}, {3, 5, 10}}; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(100, result); }
[Fact] internal void TestMaxValueAtLastPosition() { int N = 5; int M = 2; int[,] A = new int[,] {{1, 3, 10}, {4, 5, 100}}; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(100, result); }
[Fact] internal void TestOverlappingRangesWithAccumulation() { int N = 5; int M = 3; int[,] A = new int[,] {{1, 4, 5}, {2, 5, 10}, {3, 4, 15}}; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(30, result); }
[Fact] internal void TestSingleElementRanges() { int N = 5; int M = 3; int[,] A = new int[,] {{1, 1, 10}, {3, 3, 20}, {5, 5, 15}}; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(0, result); }
[Fact] internal void TestLargeValues() { int N = 3; int M = 2; int[,] A = new int[,] {{1, 3, 1000000}, {2, 3, 500000}}; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(1500000, result); }
[Fact] internal void TestConsecutiveRanges() { int N = 10; int M = 5; int[,] A = new int[,] {{1, 3, 10}, {3, 5, 20}, {5, 7, 30}, {7, 9, 40}, {9, 10, 50}}; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(50, result); }
[Fact] internal void TestFullRangeCoverage() { int N = 5; int M = 1; int[,] A = new int[,] {{1, 5, 25}}; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(25, result); }

    }
}
