using Xunit;

namespace focal.Tests
{
    public class Method_id_331Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestSelectsLowestKeyAndUpdatesImprovedAdjacentNodes()
{
    var adjacencyMatrix = new float[,] {
        { 0f, 2f, 10f, 1f },
        { 2f, 0f, 4f, 3f },
        { 10f, 4f, 0f, 5f },
        { 1f, 3f, 5f, 0f }
    };
    var key = new float[] { 0f, 8f, 4f, 2f };
    var added = new bool[] { false, false, false, false };
    var parent = new int[] { -1, -1, -1, -1 };

    Method_id_331.GetNextNode(adjacencyMatrix, key, added, parent);

    Assert.Equal(new float[] { 0f, 2f, 4f, 1f }, key);
    Assert.Equal(new bool[] { true, false, false, false }, added);
    Assert.Equal(new int[] { -1, 0, -1, 0 }, parent);
}
[Fact]
void TestSkipsAddedNodesAndSelectsSmallestUnaddedKey()
{
    var adjacencyMatrix = new float[,] {
        { 0f, 2f, 9f },
        { 2f, 0f, 1f },
        { 9f, 1f, 0f }
    };
    var key = new float[] { 0f, 7f, 3f };
    var added = new bool[] { true, false, false };
    var parent = new int[] { -1, 0, 0 };

    Method_id_331.GetNextNode(adjacencyMatrix, key, added, parent);

    Assert.Equal(new float[] { 0f, 1f, 3f }, key);
    Assert.Equal(new bool[] { true, false, true }, added);
    Assert.Equal(new int[] { -1, 2, 0 }, parent);
}
[Fact]
void TestThrowsWhenNoKeyIsLessThanPositiveInfinity()
{
    var adjacencyMatrix = new float[,] {
        { 0f, 1f },
        { 1f, 0f }
    };
    var key = new float[] { float.PositiveInfinity, float.PositiveInfinity };
    var added = new bool[] { false, false };
    var parent = new int[] { -1, -1 };

    Assert.Throws<IndexOutOfRangeException>(() => Method_id_331.GetNextNode(adjacencyMatrix, key, added, parent));
}
[Fact]
void TestThrowsWhenEveryNodeIsAlreadyAdded()
{
    var adjacencyMatrix = new float[,] { { 0f } };
    var key = new float[] { 0f };
    var added = new bool[] { true };
    var parent = new int[] { -1 };

    Assert.Throws<IndexOutOfRangeException>(() => Method_id_331.GetNextNode(adjacencyMatrix, key, added, parent));
}

    }
}
