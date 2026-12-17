using Xunit;

namespace focal.Tests
{
    public class Method_id_331Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGetNextNodeSelectsStartNodeAndUpdatesKeys() { float inf = float.PositiveInfinity; float[,] m = new float[,] { { 0f, 2f, inf }, { 2f, 0f, 3f }, { inf, 3f, 0f } }; float[] key = new float[] { 0f, inf, inf }; bool[] added = new bool[] { false, false, false }; int[] parent = new int[] { -1, -1, -1 }; Method_id_331.GetNextNode(m, key, added, parent); Assert.True(added[0]); Assert.False(added[1]); Assert.False(added[2]); Assert.Equal(2f, key[1]); Assert.Equal(inf, key[2]); Assert.Equal(0, parent[1]); Assert.Equal(-1, parent[2]); }
[Fact] public void TestGetNextNodeSkipsAddedNodesAndPicksMinimumKey() { float inf = float.PositiveInfinity; float[,] m = new float[,] { { 0f, 2f, 5f }, { 2f, 0f, 1f }, { 5f, 1f, 0f } }; float[] key = new float[] { 0f, 2f, 5f }; bool[] added = new bool[] { true, false, false }; int[] parent = new int[] { -1, 0, 0 }; Method_id_331.GetNextNode(m, key, added, parent); Assert.True(added[1]); Assert.False(added[2]); Assert.Equal(1f, key[2]); Assert.Equal(1, parent[2]); Assert.Equal(0f, key[0]); Assert.Equal(-1, parent[0]); }
[Fact] public void TestGetNextNodeDoesNotUpdateKeyWhenNewWeightIsNotSmaller() { float[,] m = new float[,] { { 0f, 1f, 10f }, { 1f, 0f, 4f }, { 10f, 4f, 0f } }; float[] key = new float[] { 0f, 1f, 3f }; bool[] added = new bool[] { true, false, false }; int[] parent = new int[] { -1, 0, 0 }; Method_id_331.GetNextNode(m, key, added, parent); Assert.True(added[1]); Assert.Equal(3f, key[2]); Assert.Equal(0, parent[2]); }
[Fact] public void TestGetNextNodeNoCandidateThrowsIndexOutOfRangeException() { float inf = float.PositiveInfinity; float[,] m = new float[,] { { 0f, inf }, { inf, 0f } }; float[] key = new float[] { inf, inf }; bool[] added = new bool[] { false, false }; int[] parent = new int[] { -1, -1 }; Assert.Throws<IndexOutOfRangeException>(() => Method_id_331.GetNextNode(m, key, added, parent)); }
[Fact] public void TestGetNextNodeSingleNodeGraph() { float[,] m = new float[,] { { 0f } }; float[] key = new float[] { 0f }; bool[] added = new bool[] { false }; int[] parent = new int[] { -1 }; Method_id_331.GetNextNode(m, key, added, parent); Assert.True(added[0]); Assert.Equal(0f, key[0]); Assert.Equal(-1, parent[0]); }

    }
}
