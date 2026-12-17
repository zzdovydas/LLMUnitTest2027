using Xunit;

namespace focal.Tests
{
    public class Method_id_331Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void GetNextNodeUpdatesKeyAndParent() { float[,] adjacencyMatrix = new float[,] { { 0, 2, 3 }, { 2, 0, 4 }, { 3, 4, 0 } }; float[] key = new float[] { 0, float.PositiveInfinity, float.PositiveInfinity }; bool[] added = new bool[] { false, false, false }; int[] parent = new int[] { -1, -1, -1 }; Method_id_331.GetNextNode(adjacencyMatrix, key, added, parent); Assert.True(added[0]); Assert.False(added[1]); Assert.False(added[2]); Assert.Equal(2, key[1]); Assert.Equal(3, key[2]); Assert.Equal(0, parent[1]); Assert.Equal(0, parent[2]); }
[Fact] public void GetNextNodeDoesNotUpdateIfWeightIsGreater() { float[,] adjacencyMatrix = new float[,] { { 0, 5 }, { 5, 0 } }; float[] key = new float[] { 3, 0 }; bool[] added = new bool[] { false, false }; int[] parent = new int[] { -1, -1 }; Method_id_331.GetNextNode(adjacencyMatrix, key, added, parent); Assert.True(added[1]); Assert.False(added[0]); Assert.Equal(3, key[0]); Assert.Equal(-1, parent[0]); }
[Fact] public void GetNextNodeDoesNotUpdateAddedNodes() { float[,] adjacencyMatrix = new float[,] { { 0, 2 }, { 2, 0 } }; float[] key = new float[] { 5, 0 }; bool[] added = new bool[] { true, false }; int[] parent = new int[] { -1, -1 }; Method_id_331.GetNextNode(adjacencyMatrix, key, added, parent); Assert.True(added[1]); Assert.Equal(5, key[0]); Assert.Equal(-1, parent[0]); }
[Fact] public void GetNextNodeThrowsWhenNoNodeFound() { float[,] adjacencyMatrix = new float[,] { { 0 } }; float[] key = new float[] { float.PositiveInfinity }; bool[] added = new bool[] { true }; int[] parent = new int[] { -1 }; Assert.Throws<IndexOutOfRangeException>(() => Method_id_331.GetNextNode(adjacencyMatrix, key, added, parent)); }
[Fact] public void GetNextNodeThrowsWhenAllKeysAreInfinity() { float[,] adjacencyMatrix = new float[,] { { 0, 1 }, { 1, 0 } }; float[] key = new float[] { float.PositiveInfinity, float.PositiveInfinity }; bool[] added = new bool[] { false, false }; int[] parent = new int[] { -1, -1 }; Assert.Throws<IndexOutOfRangeException>(() => Method_id_331.GetNextNode(adjacencyMatrix, key, added, parent)); }

    }
}
