using Xunit;

namespace focal.Tests
{
    public class Method_id_329Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestValidUndirectedGraphDoesNotThrow() { var adj = new Dictionary<int, float>[3]; adj[0] = new Dictionary<int, float> { { 1, 1.0f }, { 2, 2.0f } }; adj[1] = new Dictionary<int, float> { { 0, 1.0f }, { 2, 3.0f } }; adj[2] = new Dictionary<int, float> { { 0, 2.0f }, { 1, 3.0f } }; Method_id_329.ValidateGraph(adj); }
[Fact] internal void TestMissingReverseEdgeThrowsArgumentException() { var adj = new Dictionary<int, float>[2]; adj[0] = new Dictionary<int, float> { { 1, 1.0f } }; adj[1] = new Dictionary<int, float>(); var exception = Assert.Throws<ArgumentException>(() => Method_id_329.ValidateGraph(adj)); Assert.Equal("Graph must be undirected!", exception.Message); }
[Fact] internal void TestDifferentEdgeWeightsThrowsArgumentException() { var adj = new Dictionary<int, float>[2]; adj[0] = new Dictionary<int, float> { { 1, 1.0f } }; adj[1] = new Dictionary<int, float> { { 0, 2.0f } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_329.ValidateGraph(adj)); Assert.Equal("Graph must be undirected!", exception.Message); }
[Fact] internal void TestEmptyGraphDoesNotThrow() { var adj = new Dictionary<int, float>[0]; Method_id_329.ValidateGraph(adj); }
[Fact] internal void TestGraphWithNoEdgesDoesNotThrow() { var adj = new Dictionary<int, float>[3]; adj[0] = new Dictionary<int, float>(); adj[1] = new Dictionary<int, float>(); adj[2] = new Dictionary<int, float>(); Method_id_329.ValidateGraph(adj); }
[Fact] internal void TestSelfLoopValidGraph() { var adj = new Dictionary<int, float>[1]; adj[0] = new Dictionary<int, float> { { 0, 5.0f } }; Method_id_329.ValidateGraph(adj); }
[Fact] internal void TestEdgeWeightDifferenceAtThreshold() { var adj = new Dictionary<int, float>[2]; adj[0] = new Dictionary<int, float> { { 1, 1.0f } }; adj[1] = new Dictionary<int, float> { { 0, 1.0000001f } }; Method_id_329.ValidateGraph(adj); }
[Fact] internal void TestEdgeWeightDifferenceBeyondThreshold() { var adj = new Dictionary<int, float>[2]; adj[0] = new Dictionary<int, float> { { 1, 1.0f } }; adj[1] = new Dictionary<int, float> { { 0, 1.000002f } }; var exception = Assert.Throws<ArgumentException>(() => Method_id_329.ValidateGraph(adj)); Assert.Equal("Graph must be undirected!", exception.Message); }
[Fact] internal void TestComplexValidGraph() { var adj = new Dictionary<int, float>[4]; adj[0] = new Dictionary<int, float> { { 1, 1.5f }, { 3, 2.5f } }; adj[1] = new Dictionary<int, float> { { 0, 1.5f }, { 2, 3.5f } }; adj[2] = new Dictionary<int, float> { { 1, 3.5f }, { 3, 4.5f } }; adj[3] = new Dictionary<int, float> { { 0, 2.5f }, { 2, 4.5f } }; Method_id_329.ValidateGraph(adj); }
[Fact] internal void TestGraphWithMultipleEdgesPerNode() { var adj = new Dictionary<int, float>[3]; adj[0] = new Dictionary<int, float> { { 1, 1.0f }, { 2, 2.0f } }; adj[1] = new Dictionary<int, float> { { 0, 1.0f } }; adj[2] = new Dictionary<int, float> { { 0, 2.0f } }; Method_id_329.ValidateGraph(adj); }

    }
}
