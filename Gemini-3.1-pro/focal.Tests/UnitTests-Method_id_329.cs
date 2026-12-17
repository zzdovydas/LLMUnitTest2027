using Xunit;

namespace focal.Tests
{
    public class Method_id_329Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyGraphPasses() { var adj = new Dictionary<int, float>[0]; var ex = Record.Exception(() => Method_id_329.ValidateGraph(adj)); Assert.Null(ex); }
[Fact] public void TestNoEdgesGraphPasses() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float>(), new Dictionary<int, float>() }; var ex = Record.Exception(() => Method_id_329.ValidateGraph(adj)); Assert.Null(ex); }
[Fact] public void TestValidUndirectedGraphPasses() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float> { { 1, 1.5f }, { 2, 2.0f } }, new Dictionary<int, float> { { 0, 1.5f } }, new Dictionary<int, float> { { 0, 2.0f } } }; var ex = Record.Exception(() => Method_id_329.ValidateGraph(adj)); Assert.Null(ex); }
[Fact] public void TestMissingReciprocalEdgeThrowsArgumentException() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float> { { 1, 1.5f } }, new Dictionary<int, float>() }; Assert.Throws<ArgumentException>(() => Method_id_329.ValidateGraph(adj)); }
[Fact] public void TestDifferentWeightReciprocalEdgeThrowsArgumentException() { var adj = new Dictionary<int, float>[] { new Dictionary<int, float> { { 1, 1.5f } }, new Dictionary<int, float> { { 0, 2.5f } } }; Assert.Throws<ArgumentException>(() => Method_id_329.ValidateGraph(adj)); }

    }
}
