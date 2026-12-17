using Xunit;

namespace focal.Tests
{
    public class Method_id_169Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsWinnerReturnsNWhenNumIsZero() { Arrange:MethodId169 instance = new MethodId169();char[] info = new char[9];int num = 0;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('n', result); }
[Fact] public void IsWinnerReturnsNWhenNumIsOne() { Arrange:MethodId169 instance = new MethodId169();char[] info = new char[9];int num = 1;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('n', result); }
[Fact] public void IsWinnerReturnsNWhenNumIsTwo() { Arrange:MethodId169 instance = new MethodId169();char[] info = new char[9];int num = 2;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('n', result); }
[Fact] public void IsWinnerReturnsXForDiagonalTopLeftToBottomRightX() { Arrange:MethodId169 instance = new MethodId169();char[] info = { 'x', '_', '_', '_', 'x', '_', '_', '_', 'x' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('x', result); }
[Fact] public void IsWinnerReturnsOForDiagonalTopLeftToBottomRightO() { Arrange:MethodId169 instance = new MethodId169();char[] info = { 'o', '_', '_', '_', 'o', '_', '_', '_', 'o' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('o', result); }
[Fact] public void IsWinnerReturnsXForDiagonalTopRightToBottomLeftX() { Arrange:MethodId169 instance = new MethodId169();char[] info = { '_', '_', 'x', '_', 'x', '_', 'x', '_', '_' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('x', result); }
[Fact] public void IsWinnerReturnsOForDiagonalTopRightToBottomLeftO() { Arrange:MethodId169 instance = new MethodId169();char[] info = { '_', '_', 'o', '_', 'o', '_', 'o', '_', '_' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('o', result); }
[Fact] public void IsWinnerReturnsXForColumnOneX() { Arrange:MethodId169 instance = new MethodId169();char[] info = { 'x', '_', '_', 'x', '_', '_', 'x', '_', '_' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('x', result); }
[Fact] public void IsWinnerReturnsOForColumnOneO() { Arrange:MethodId169 instance = new MethodId169();char[] info = { 'o', '_', '_', 'o', '_', '_', 'o', '_', '_' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('o', result); }
[Fact] public void IsWinnerReturnsXForColumnTwoX() { Arrange:MethodId169 instance = new MethodId169();char[] info = { '_', 'x', '_', '_', 'x', '_', '_', 'x', '_' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('x', result); }
[Fact] public void IsWinnerReturnsOForColumnTwoO() { Arrange:MethodId169 instance = new MethodId169();char[] info = { '_', 'o', '_', '_', 'o', '_', '_', 'o', '_' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('o', result); }
[Fact] public void IsWinnerReturnsXForColumnThreeX() { Arrange:MethodId169 instance = new MethodId169();char[] info = { '_', '_', 'x', '_', '_', 'x', '_', '_', 'x' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('x', result); }
[Fact] public void IsWinnerReturnsOForColumnThreeO() { Arrange:MethodId169 instance = new MethodId169();char[] info = { '_', '_', 'o', '_', '_', 'o', '_', '_', 'o' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('o', result); }
[Fact] public void IsWinnerReturnsXForRowOneX() { Arrange:MethodId169 instance = new MethodId169();char[] info = { 'x', 'x', 'x', '_', '_', '_', '_', '_', '_' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('x', result); }
[Fact] public void IsWinnerReturnsOForRowOneO() { Arrange:MethodId169 instance = new MethodId169();char[] info = { 'o', 'o', 'o', '_', '_', '_', '_', '_', '_' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('o', result); }
[Fact] public void IsWinnerReturnsXForRowTwoX() { Arrange:MethodId169 instance = new MethodId169();char[] info = { '_', '_', '_', 'x', 'x', 'x', '_', '_', '_' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('x', result); }
[Fact] public void IsWinnerReturnsOForRowTwoO() { Arrange:MethodId169 instance = new MethodId169();char[] info = { '_', '_', '_', 'o', 'o', 'o', '_', '_', '_' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('o', result); }
[Fact] public void IsWinnerReturnsXForRowThreeX() { Arrange:MethodId169 instance = new MethodId169();char[] info = { '_', '_', '_', '_', '_', '_', 'x', 'x', 'x' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('x', result); }
[Fact] public void IsWinnerReturnsOForRowThreeO() { Arrange:MethodId169 instance = new MethodId169();char[] info = { '_', '_', '_', '_', '_', '_', 'o', 'o', 'o' };int num = 5;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('o', result); }
[Fact] public void IsWinnerReturnsNForNoWinner() { Arrange:MethodId169 instance = new MethodId169();char[] info = { 'x', 'o', 'x', 'o', 'x', 'o', 'o', 'x', 'o' };int num = 9;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('n', result); }
[Fact] public void IsWinnerReturnsNForPartiallyFilledBoardNoWinner() { Arrange:MethodId169 instance = new MethodId169();char[] info = { 'x', '_', 'o', '_', 'x', '_', 'o', '_', '_' };int num = 4;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('n', result); }
[Fact] public void IsWinnerReturnsNForEmptyBoardWithNumGreaterThanTwo() { Arrange:MethodId169 instance = new MethodId169();char[] info = { '_', '_', '_', '_', '_', '_', '_', '_', '_' };int num = 3;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('n', result); }
[Fact] public void IsWinnerReturnsNForMixedBoardNoWinner() { Arrange:MethodId169 instance = new MethodId169();char[] info = { 'x', 'o', 'x', 'x', 'o', 'o', 'o', 'x', 'x' };int num = 9;Act:char result = instance.is_winner(info, num);Assert:Xunit.Assert.Equal('n', result); }

    }
}
