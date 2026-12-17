using Xunit;

namespace focal.Tests
{
    public class Method_id_169Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNumAtUpperNonWinningBoundaryReturnsN() { var sut = new Method_id_169(); var info = new[] { 'x', 'o', 'x', 'o', 'x', 'o', 'o', 'x', 'o' }; var result = sut.is_winner(info, 2); Assert.Equal('n', result); }
[Fact] void TestNumBelowWinningBoundaryReturnsN() { var sut = new Method_id_169(); var info = new[] { 'x', 'x', 'x', 'o', 'o', 'o', 'o', 'o', 'o' }; var result = sut.is_winner(info, -1); Assert.Equal('n', result); }
[Fact] void TestXMainDiagonalReturnsX() { var sut = new Method_id_169(); var info = new[] { 'x', '-', '-', '-', 'x', '-', '-', '-', 'x' }; var result = sut.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] void TestOMainDiagonalReturnsO() { var sut = new Method_id_169(); var info = new[] { 'o', '-', '-', '-', 'o', '-', '-', '-', 'o' }; var result = sut.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] void TestXOtherDiagonalReturnsX() { var sut = new Method_id_169(); var info = new[] { '-', '-', 'x', '-', 'x', '-', 'x', '-', '-' }; var result = sut.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] void TestOOtherDiagonalReturnsO() { var sut = new Method_id_169(); var info = new[] { '-', '-', 'o', '-', 'o', '-', 'o', '-', '-' }; var result = sut.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] void TestXLeftColumnReturnsX() { var sut = new Method_id_169(); var info = new[] { 'x', '-', '-', 'x', '-', '-', 'x', '-', '-' }; var result = sut.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] void TestOLeftColumnReturnsO() { var sut = new Method_id_169(); var info = new[] { 'o', '-', '-', 'o', '-', '-', 'o', '-', '-' }; var result = sut.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] void TestXRightColumnReturnsX() { var sut = new Method_id_169(); var info = new[] { '-', '-', 'x', '-', '-', 'x', '-', '-', 'x' }; var result = sut.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] void TestORightColumnReturnsO() { var sut = new Method_id_169(); var info = new[] { '-', '-', 'o', '-', '-', 'o', '-', '-', 'o' }; var result = sut.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] void TestXMiddleColumnReturnsX() { var sut = new Method_id_169(); var info = new[] { '-', 'x', '-', '-', 'x', '-', '-', 'x', '-' }; var result = sut.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] void TestOMiddleColumnReturnsO() { var sut = new Method_id_169(); var info = new[] { '-', 'o', '-', '-', 'o', '-', '-', 'o', '-' }; var result = sut.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] void TestXTopRowReturnsX() { var sut = new Method_id_169(); var info = new[] { 'x', 'x', 'x', '-', '-', '-', '-', '-', '-' }; var result = sut.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] void TestOTopRowReturnsO() { var sut = new Method_id_169(); var info = new[] { 'o', 'o', 'o', '-', '-', '-', '-', '-', '-' }; var result = sut.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] void TestXMiddleRowReturnsX() { var sut = new Method_id_169(); var info = new[] { '-', '-', '-', 'x', 'x', 'x', '-', '-', '-' }; var result = sut.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] void TestOMiddleRowReturnsO() { var sut = new Method_id_169(); var info = new[] { '-', '-', '-', 'o', 'o', 'o', '-', '-', '-' }; var result = sut.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] void TestXBottomRowReturnsX() { var sut = new Method_id_169(); var info = new[] { '-', '-', '-', '-', '-', '-', 'x', 'x', 'x' }; var result = sut.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] void TestOBottomRowReturnsO() { var sut = new Method_id_169(); var info = new[] { '-', '-', '-', '-', '-', '-', 'o', 'o', 'o' }; var result = sut.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] void TestNoWinningLineReturnsN() { var sut = new Method_id_169(); var info = new[] { '-', '-', '-', '-', '-', '-', '-', '-', '-' }; var result = sut.is_winner(info, 3); Assert.Equal('n', result); }
[Fact] void TestNullInfoBelowWinningBoundaryReturnsN() { var sut = new Method_id_169(); var result = sut.is_winner(null, 2); Assert.Equal('n', result); }
[Fact] void TestNullInfoAboveWinningBoundaryThrowsNullReferenceException() { var sut = new Method_id_169(); Assert.Throws<NullReferenceException>(() => sut.is_winner(null, 3)); }
[Fact] void TestEmptyInfoAboveWinningBoundaryThrowsIndexOutOfRangeException() { var sut = new Method_id_169(); Assert.Throws<IndexOutOfRangeException>(() => sut.is_winner(Array.Empty<char>(), 3)); }

    }
}
