using Xunit;

namespace focal.Tests
{
    public class Method_id_432Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBasicFunctionality() { int N = 5; int M = 1; int[,] A = { {1, 3, 10} }; int expected = 10; int actual = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(expected, actual); }
[Fact] public void TestMultipleOverlappingOperations() { int N = 5; int M = 3; int[,] A = { {1, 3, 10}, {2, 4, 5}, {3, 5, 2} }; int expected = 15; int actual = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(expected, actual); }
[Fact] public void TestNoOperationsMIsZero() { int N = 3; int M = 0; int[,] A = new int[0, 3]; int expected = 0; int actual = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(expected, actual); }
[Fact] public void TestNIsOne() { int N = 1; int M = 1; int[,] A = { {1, 1, 5} }; int expected = 0; int actual = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(expected, actual); }
[Fact] public void TestRangeStartsAndEndsAtSameIndex() { int N = 3; int M = 1; int[,] A = { {1, 1, 10} }; int expected = 0; int actual = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(expected, actual); }
[Fact] public void TestNegativeValuesAdded() { int N = 3; int M = 1; int[,] A = { {1, 3, -5} }; int expected = 0; int actual = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(expected, actual); }
[Fact] public void TestMixedValuesAndSomeNegative() { int N = 5; int M = 3; int[,] A = { {1, 3, 10}, {2, 4, -15}, {3, 5, -2} }; int expected = 10; int actual = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(expected, actual); }
[Fact] public void TestMaxAtEndOfUpdatedRange() { int N = 5; int M = 2; int[,] A = { {1, 3, 5}, {4, 5, 20} }; int expected = 20; int actual = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(expected, actual); }
[Fact] public void TestNIsSmallMIsLarge() { int N = 2; int M = 3; int[,] A = { {1, 2, 5}, {1, 2, 3}, {1, 2, 2} }; int expected = 10; int actual = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(expected, actual); }
[Fact] public void TestAllElementsBecomeZero() { int N = 3; int M = 2; int[,] A = { {1, 2, 5}, {1, 2, -5} }; int expected = 0; int actual = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(expected, actual); }

    }
}
