using Xunit;

namespace focal.Tests
{
    public class Method_id_408Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBothStringsNonEmptyWalksThroughAllBranches() { char[,] matrix = new char[,] { { 'i', 'd', 'x', 'x' }, { 'x', 'x', 'd', 'i' }, { 'x', 'x', 'i', 'd' } }; string resA = "ab", resB = "xy"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("ab", resA); Assert.Equal("x-", resB); }
[Fact] public void TestWalkBackwardsUsesInsertBranch() { char[,] matrix = new char[,] { { 'x', 'x', 'x' }, { 'x', 'x', 'i' }, { 'x', 'x', 'x' } }; string resA = "a", resB = "bc"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("-", resA); Assert.Equal("c", resB); }
[Fact] public void TestWalkBackwardsUsesDeleteBranch() { char[,] matrix = new char[,] { { 'x', 'd', 'x' }, { 'x', 'x', 'x' }, { 'x', 'x', 'x' } }; string resA = "ab", resB = "z"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("a", resA); Assert.Equal("-", resB); }
[Fact] public void TestWalkBackwardsUsesDefaultBranch() { char[,] matrix = new char[,] { { 'x', 'x', 'x' }, { 'x', 'x', 'x' }, { 'x', 'x', 'x' } }; string resA = "p", resB = "q"; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("p", resA); Assert.Equal("q", resB); }
[Fact] public void TestWalkBackwardsWithEmptyStringsNoLoop() { char[,] matrix = new char[,] { { 'd' } }; string resA = "", resB = ""; Method_id_408.WalkBackwards(matrix, ref resA, ref resB); Assert.Equal("", resA); Assert.Equal("", resB); }

    }
}
