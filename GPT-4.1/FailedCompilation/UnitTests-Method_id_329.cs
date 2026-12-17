using Xunit;

namespace focal.Tests
{
    public class Method_id_329Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ValidateGraphWithValidUndirectedGraphDoesNotThrow() { var adj = new Dictionary<int, float>[2]; adj[0] = new Dictionary<int, float> { { 1, 2.0f } }; adj[1] = new Dictionary<int, float> { { 0, 2.0f } }; Method_id_329.ValidateGraph(adj); }
[Fact] public void ValidateGraphWithMismatchedWeightThrowsArgumentException() { var adj = new Dictionary<int, float>[2]; adj[0] = new Dictionary<int, float> { { 1, 2.0f } }; adj[1] = new Dictionary<int, float> { { 0, 2.1f } }; Assert.Throws<ArgumentException>(() => Method_id_329.ValidateGraph(adj)); }
[Fact] public void ValidateGraphWithMissingReverseEdgeThrowsArgumentException() { var adj = new Dictionary<int, float>[2]; adj[0] = new Dictionary<int, float> { { 1, 3.5f } }; adj[1] = new Dictionary<int, float>(); Assert.Throws<ArgumentException>(() => Method_id_329.ValidateGraph(adj)); }
[Fact] public void ValidateGraphWithSelfLoopValidDoesNotThrow() { var adj = new Dictionary<int, float>[1]; adj[0] = new Dictionary<int, float> { { 0, 1.0f } }; Method_id_329.ValidateGraph(adj); }
[Fact] public void ValidateGraphWithSelfLoopMismatchedValueThrowsArgumentException() { var adj = new Dictionary<int, float>[1]; adj[0] = new Dictionary<int, float> { { 0, 1.0f } }; // Make value internally inconsistent adj[0][0] = 2.0f; adj[0].Add(0, 1.0f); Assert.Throws<ArgumentException>(() => Method_id_329.ValidateGraph(adj)); }
[Fact] public void ValidateGraphWithEmptyGraphDoesNotThrow() { var adj = new Dictionary<int, float>[0]; Method_id_329.ValidateGraph(adj); }

    }
}
