using Xunit;

namespace focal.Tests
{
    public class Method_id_329Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ValidateGraphEmptyAdjacencyListNoException() { var adj = new Dictionary<int, float>[0]; var exception = Record.Exception(() => Method_id_329.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void ValidateGraphGraphWithNodesButNoEdgesNoException() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float>(), new Dictionary<int, float>() }; var exception = Record.Exception(() => Method_id_329.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void ValidateGraphSimpleUndirectedGraphNoException() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float>() { { 1, 0.5f } }, new Dictionary<int, float>() { { 0, 0.5f } } }; var exception = Record.Exception(() => Method_id_329.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void ValidateGraphUndirectedGraphWithMultipleEdgesNoException() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float>() { { 1, 0.5f }, { 2, 0.1f } }, new Dictionary<int, float>() { { 0, 0.5f }, { 2, 0.8f } }, new Dictionary<int, float>() { { 0, 0.1f }, { 1, 0.8f } } }; var exception = Record.Exception(() => Method_id_329.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void ValidateGraphGraphWithSelfLoopNoException() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float>() { { 0, 1.0f } } }; var exception = Record.Exception(() => Method_id_329.ValidateGraph(adj)); Assert.Null(exception); }
[Fact] public void ValidateGraphMissingReverseEdgeThrowsArgumentException() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float>() { { 1, 0.5f } }, new Dictionary<int, float>() }; var exception = Record.Exception(() => Method_id_329.ValidateGraph(adj)); Assert.NotNull(exception); Assert.IsType<ArgumentException>(exception); Assert.Equal(

    }
}
