using Xunit;

namespace focal.Tests
{
    public class Method_id_432Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleOperationReturnsMax() { int N = 5; int M = 1; int[,] A = new int[,] { { 1, 3, 10 } }; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(10, result); }
[Fact] public void TestOverlappingOperationsReturnsMax() { int N = 5; int M = 2; int[,] A = new int[,] { { 1, 3, 5 }, { 2, 5, 3 } }; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(8, result); }
[Fact] public void TestNoOperationsReturnsZero() { int N = 3; int M = 0; int[,] A = new int[0, 3]; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(0, result); }
[Fact] public void TestMaxAtLaterIndexReturnsMax() { int N = 4; int M = 1; int[,] A = new int[,] { { 3, 4, 7 } }; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(7, result); }
[Fact] public void TestSingleElementArrayReturnsZero() { int N = 1; int M = 1; int[,] A = new int[,] { { 1, 1, 5 } }; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(0, result); }
[Fact] public void TestNegativeValuesReturnsZeroAsMax() { int N = 3; int M = 1; int[,] A = new int[,] { { 1, 3, -5 } }; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(0, result); }
[Fact] public void TestMaxAtFirstIndexReturnsFirstValue() { int N = 3; int M = 1; int[,] A = new int[,] { { 1, 2, 4 } }; int result = Method_id_432.GetHighestValueFromArray(N, M, A); Assert.Equal(4, result); }
[Fact] public void TestEndIndexOutOfRangeThrowsIndexOutOfRangeException() { int N = 2; int M = 1; int[,] A = new int[,] { { 1, 5, 3 } }; Assert.Throws<IndexOutOfRangeException>(() => Method_id_432.GetHighestValueFromArray(N, M, A)); }
[Fact] public void TestZeroSizeArrayThrowsIndexOutOfRangeException() { int N = 0; int M = 0; int[,] A = new int[0, 3]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_432.GetHighestValueFromArray(N, M, A)); }

    }
}
