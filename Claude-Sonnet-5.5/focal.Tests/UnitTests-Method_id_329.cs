using Xunit;

namespace focal.Tests
{
    public class Method_id_329Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyGraphDoesNotThrow() { var adj = new Dictionary<int, float>[0]; var exception = Record.Exception(() => Method_id_329.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void TestGraphWithNoEdgesDoesNotThrow() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float>(), new Dictionary<int, float>() }; var exception = Record.Exception(() => Method_id_329.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void TestValidUndirectedGraphDoesNotThrow() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float> { { 1, 2.5f } }, new Dictionary<int, float> { { 0, 2.5f } } }; var exception = Record.Exception(() => Method_id_329.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void TestMissingReverseEdgeThrowsArgumentException() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float> { { 1, 1.0f } }, new Dictionary<int, float>() }; var ex = Assert.Throws<ArgumentException>(() => Method_id_329.ValidateGraph(adj)); Assert.Equal("Graph must be undirected!", ex.Message); }
[Fact] public void TestDifferentWeightsThrowsArgumentException() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float> { { 1, 1.0f } }, new Dictionary<int, float> { { 0, 2.0f } } }; var ex = Assert.Throws<ArgumentException>(() => Method_id_329.ValidateGraph(adj)); Assert.Equal("Graph must be undirected!", ex.Message); }
[Fact] public void TestWeightsWithinToleranceDoesNotThrow() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float> { { 1, 1.0f } }, new Dictionary<int, float> { { 0, 1.0000001f } } }; var exception = Record.Exception(() => Method_id_329.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void TestSelfLoopDoesNotThrow() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float> { { 0, 3.0f } } }; var exception = Record.Exception(() => Method_id_329.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void TestMissingReverseEdgeInLaterNodeThrowsArgumentException() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float> { { 1, 1.0f } }, new Dictionary<int, float> { { 0, 1.0f }, { 2, 4.0f } }, new Dictionary<int, float>() }; Assert.Throws<ArgumentException>(() => Method_id_329.ValidateGraph(adj)); }

    }
}
