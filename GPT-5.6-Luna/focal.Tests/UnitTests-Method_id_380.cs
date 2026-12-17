using Xunit;

namespace focal.Tests
{
    public class Method_id_380Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SearchReturnsMatchingIndexForSingleElement() { var input = new[] { 42 }; var result = Method_id_380.Search(input, 0, 0, 42); Assert.Equal(0, result); }
[Fact] public void SearchReturnsMinusOneForNonMatchingSingleElement() { var input = new[] { 42 }; var result = Method_id_380.Search(input, 0, 0, 7); Assert.Equal(-1, result); }
[Fact] public void SearchReturnsIndexWhenMiddleElementMatches() { var input = new[] { 1, 3, 5, 7, 9 }; var result = Method_id_380.Search(input, 0, 4, 5); Assert.Equal(2, result); }
[Fact] public void SearchMovesUpperBoundAndFindsMatch() { var input = new[] { 1, 3, 5, 7, 9 }; var result = Method_id_380.Search(input, 0, 4, 3); Assert.Equal(1, result); }
[Fact] public void SearchMovesUpperBoundAndFindsLeftBoundaryMatch() { var input = new[] { 1, 3, 5, 7, 9 }; var result = Method_id_380.Search(input, 0, 4, 1); Assert.Equal(0, result); }
[Fact] public void SearchReturnsMinusOneWhenElementIsBelowRange() { var input = new[] { 1, 3, 5, 7, 9 }; var result = Method_id_380.Search(input, 0, 4, 0); Assert.Equal(-1, result); }
[Fact] public void SearchMovesLowerBoundAndFindsMiddleMatch() { var input = new[] { 1, 3, 5, 7, 9 }; var result = Method_id_380.Search(input, 0, 4, 7); Assert.Equal(3, result); }
[Fact] public void SearchMovesLowerBoundAndFindsRightBoundaryMatch() { var input = new[] { 1, 3, 5, 7, 9 }; var result = Method_id_380.Search(input, 0, 4, 9); Assert.Equal(4, result); }
[Fact] public void SearchReturnsMinusOneWhenElementIsAboveRange() { var input = new[] { 1, 3, 5, 7, 9 }; var result = Method_id_380.Search(input, 0, 4, 10); Assert.Equal(-1, result); }
[Fact] public void SearchHandlesLowerThenUpperBoundMovement() { var input = new[] { 1, 3, 5, 7, 9 }; var result = Method_id_380.Search(input, 0, 4, 6); Assert.Equal(-1, result); }
[Fact] public void SearchFindsElementWithinNonZeroSubrange() { var input = new[] { 0, 2, 4, 6, 8, 10 }; var result = Method_id_380.Search(input, 1, 4, 6); Assert.Equal(3, result); }
[Fact] public void SearchReturnsMatchingIndexForDuplicateValues() { var input = new[] { 1, 2, 2, 2, 3 }; var result = Method_id_380.Search(input, 0, 4, 2); Assert.Equal(2, result); }
[Fact] public void SearchFindsNegativeValueAtSubrangeBoundary() { var input = new[] { -10, -5, 0, 5, 10 }; var result = Method_id_380.Search(input, 1, 4, -5); Assert.Equal(1, result); }
[Fact] public void SearchThrowsForEmptyInputRange() { var input = new int[0]; Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_380.Search(input, 0, -1, 1)); }
[Fact] public void SearchThrowsForNullInput() { Assert.Throws<System.NullReferenceException>(() => Method_id_380.Search(null, 0, 0, 1)); }

    }
}
