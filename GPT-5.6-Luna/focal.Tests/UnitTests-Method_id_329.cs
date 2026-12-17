using Xunit;

namespace focal.Tests
{
    public class Method_id_329Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestNullGraphThrowsNullReferenceException()
{
    System.Collections.Generic.Dictionary<int, float>[] adj = null;

    var exception = Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_329.ValidateGraph(adj));

    Xunit.Assert.NotNull(exception);
}
[Fact]
public void TestEmptyGraphReturnsNormally()
{
    var adj = new System.Collections.Generic.Dictionary<int, float>[0];
    System.Exception exception = null;

    try
    {
        Method_id_329.ValidateGraph(adj);
    }
    catch (System.Exception ex)
    {
        exception = ex;
    }

    Xunit.Assert.Null(exception);
}
[Fact]
public void TestEmptyAdjacencyEntriesReturnNormally()
{
    var adj = new System.Collections.Generic.Dictionary<int, float>[]
    {
        new System.Collections.Generic.Dictionary<int, float>(),
        new System.Collections.Generic.Dictionary<int, float>()
    };
    System.Exception exception = null;

    try
    {
        Method_id_329.ValidateGraph(adj);
    }
    catch (System.Exception ex)
    {
        exception = ex;
    }

    Xunit.Assert.Null(exception);
}
[Fact]
public void TestValidUndirectedGraphReturnsNormally()
{
    var first = new System.Collections.Generic.Dictionary<int, float>();
    var second = new System.Collections.Generic.Dictionary<int, float>();
    var third = new System.Collections.Generic.Dictionary<int, float>();
    first.Add(1, 2.5f);
    first.Add(2, -3f);
    second.Add(0, 2.5f);
    third.Add(0, -3f);
    var adj = new System.Collections.Generic.Dictionary<int, float>[] { first, second, third };
    System.Exception exception = null;

    try
    {
        Method_id_329.ValidateGraph(adj);
    }
    catch (System.Exception ex)
    {
        exception = ex;
    }

    Xunit.Assert.Null(exception);
}
[Fact]
public void TestMissingReverseEdgeThrowsArgumentException()
{
    var first = new System.Collections.Generic.Dictionary<int, float>();
    var second = new System.Collections.Generic.Dictionary<int, float>();
    first.Add(1, 2f);
    var adj = new System.Collections.Generic.Dictionary<int, float>[] { first, second };

    var exception = Xunit.Assert.Throws<System.ArgumentException>(() => Method_id_329.ValidateGraph(adj));

    Xunit.Assert.Equal("Graph must be undirected!", exception.Message);
}
[Fact]
public void TestMismatchedReverseWeightThrowsArgumentException()
{
    var first = new System.Collections.Generic.Dictionary<int, float>();
    var second = new System.Collections.Generic.Dictionary<int, float>();
    first.Add(1, 1f);
    second.Add(0, 1.000002f);
    var adj = new System.Collections.Generic.Dictionary<int, float>[] { first, second };

    var exception = Xunit.Assert.Throws<System.ArgumentException>(() => Method_id_329.ValidateGraph(adj));

    Xunit.Assert.Equal("Graph must be undirected!", exception.Message);
}
[Fact]
public void TestWeightDifferenceWithinToleranceReturnsNormally()
{
    var first = new System.Collections.Generic.Dictionary<int, float>();
    var second = new System.Collections.Generic.Dictionary<int, float>();
    first.Add(1, 0f);
    second.Add(0, 0.000001f);
    var adj = new System.Collections.Generic.Dictionary<int, float>[] { first, second };
    System.Exception exception = null;

    try
    {
        Method_id_329.ValidateGraph(adj);
    }
    catch (System.Exception ex)
    {
        exception = ex;
    }

    Xunit.Assert.Null(exception);
}
[Fact]
public void TestNullAdjacencyEntryThrowsNullReferenceException()
{
    var adj = new System.Collections.Generic.Dictionary<int, float>[] { null };

    var exception = Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_329.ValidateGraph(adj));

    Xunit.Assert.NotNull(exception);
}
[Fact]
public void TestNullReverseAdjacencyEntryThrowsNullReferenceException()
{
    var first = new System.Collections.Generic.Dictionary<int, float>();
    first.Add(1, 2f);
    var adj = new System.Collections.Generic.Dictionary<int, float>[] { first, null };

    var exception = Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_329.ValidateGraph(adj));

    Xunit.Assert.NotNull(exception);
}
[Fact]
public void TestOutOfRangeEdgeKeyThrowsIndexOutOfRangeException()
{
    var first = new System.Collections.Generic.Dictionary<int, float>();
    first.Add(-1, 2f);
    var adj = new System.Collections.Generic.Dictionary<int, float>[] { first };

    var exception = Xunit.Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_329.ValidateGraph(adj));

    Xunit.Assert.NotNull(exception);
}

    }
}
