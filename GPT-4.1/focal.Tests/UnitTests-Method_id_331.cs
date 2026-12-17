using Xunit;

namespace focal.Tests
{
    public class Method_id_331Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSimpleCaseUpdatesCorrectly() { float[,] adjacencyMatrix = new float[,] { { 0, 2, float.PositiveInfinity }, { 2, 0, 3 }, { float.PositiveInfinity, 3, 0 } }; float[] key = new float[] { 0, float.PositiveInfinity, float.PositiveInfinity }; bool[] added = new bool[] { false, false, false }; int[] parent = new int[] { -1, -1, -1 }; Method_id_331.GetNextNode(adjacencyMatrix, key, added, parent); Assert.True(added[0]); Assert.Equal(2, key[1]); Assert.Equal(0, parent[1]); Assert.Equal(float.PositiveInfinity, key[2]); }
[Fact] public void TestAlreadyAddedNodeDoesNotGetReAdded() { float[,] adjacencyMatrix = new float[,] { { 0, 1 }, { 1, 0 } }; float[] key = new float[] { float.PositiveInfinity, 0 }; bool[] added = new bool[] { true, false }; int[] parent = new int[] { -1, -1 }; Method_id_331.GetNextNode(adjacencyMatrix, key, added, parent); Assert.True(added[1]); }
[Fact] public void TestUpdateMultipleAdjacentNodes() { float[,] adjacencyMatrix = new float[,] { { 0, 1, 4 }, { 1, 0, 2 }, { 4, 2, 0 } }; float[] key = new float[] { 0, float.PositiveInfinity, float.PositiveInfinity }; bool[] added = new bool[] { false, false, false }; int[] parent = new int[] { -1, -1, -1 }; Method_id_331.GetNextNode(adjacencyMatrix, key, added, parent); Assert.Equal(1, key[1]); Assert.Equal(4, key[2]); Assert.Equal(0, parent[1]); Assert.Equal(0, parent[2]); }
[Fact] public void TestWhenAllNodesAddedNoException() { float[,] adjacencyMatrix = new float[,] { { 0 } }; float[] key = new float[] { 0 }; bool[] added = new bool[] { false }; int[] parent = new int[] { -1 }; Method_id_331.GetNextNode(adjacencyMatrix, key, added, parent); Assert.True(added[0]); }
[Fact] public void TestNoNodeCanBeAddedWillThrowIndexOutOfRangeException() { float[,] adjacencyMatrix = new float[,] { { 0, float.PositiveInfinity }, { float.PositiveInfinity, 0 } }; float[] key = new float[] { float.PositiveInfinity, float.PositiveInfinity }; bool[] added = new bool[] { true, true }; int[] parent = new int[] { -1, -1 }; Assert.Throws<IndexOutOfRangeException>(() => Method_id_331.GetNextNode(adjacencyMatrix, key, added, parent)); }

    }
}
