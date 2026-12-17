using Xunit;

namespace focal.Tests
{
    public class Method_id_489Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyPagesReturnsZero() { var sut = new Method_id_489(); var pagesWithProblems = new System.Collections.Generic.List<System.Collections.Generic.List<int>>(); var result = sut.NumberOfSpecialNumber(pagesWithProblems); Assert.Equal(0, result); }
[Fact] void TestSinglePageContainingItsPageNumberReturnsOne() { var sut = new Method_id_489(); var pagesWithProblems = new System.Collections.Generic.List<System.Collections.Generic.List<int>> { new System.Collections.Generic.List<int> { 1 } }; var result = sut.NumberOfSpecialNumber(pagesWithProblems); Assert.Equal(1, result); }
[Fact] void TestSinglePageNotContainingItsPageNumberReturnsZero() { var sut = new Method_id_489(); var pagesWithProblems = new System.Collections.Generic.List<System.Collections.Generic.List<int>> { new System.Collections.Generic.List<int> { 2, 3, 4 } }; var result = sut.NumberOfSpecialNumber(pagesWithProblems); Assert.Equal(0, result); }
[Fact] void TestAllPagesContainingTheirPageNumbersReturnsPageCount() { var sut = new Method_id_489(); var pagesWithProblems = new System.Collections.Generic.List<System.Collections.Generic.List<int>> { new System.Collections.Generic.List<int> { 1 }, new System.Collections.Generic.List<int> { 2, 8 }, new System.Collections.Generic.List<int> { 3, 9 } }; var result = sut.NumberOfSpecialNumber(pagesWithProblems); Assert.Equal(3, result); }
[Fact] void TestMixedPagesReturnsNumberOfMatchingPages() { var sut = new Method_id_489(); var pagesWithProblems = new System.Collections.Generic.List<System.Collections.Generic.List<int>> { new System.Collections.Generic.List<int> { 1, 7 }, new System.Collections.Generic.List<int> { 0 }, new System.Collections.Generic.List<int> { 3 }, new System.Collections.Generic.List<int> { 2, 8 }, new System.Collections.Generic.List<int>() }; var result = sut.NumberOfSpecialNumber(pagesWithProblems); Assert.Equal(2, result); }
[Fact] void TestDuplicatePageNumbersCountOnlyOncePerPage() { var sut = new Method_id_489(); var pagesWithProblems = new System.Collections.Generic.List<System.Collections.Generic.List<int>> { new System.Collections.Generic.List<int> { 1, 1, 1 }, new System.Collections.Generic.List<int> { 2, 2 } }; var result = sut.NumberOfSpecialNumber(pagesWithProblems); Assert.Equal(2, result); }
[Fact] void TestPageNumbersInDifferentPositionsDoNotCreateMatches() { var sut = new Method_id_489(); var pagesWithProblems = new System.Collections.Generic.List<System.Collections.Generic.List<int>> { new System.Collections.Generic.List<int> { 2 }, new System.Collections.Generic.List<int> { 1 }, new System.Collections.Generic.List<int> { 4 } }; var result = sut.NumberOfSpecialNumber(pagesWithProblems); Assert.Equal(0, result); }
[Fact] void TestNegativeAndZeroValuesDoNotMatchPositivePageNumbers() { var sut = new Method_id_489(); var pagesWithProblems = new System.Collections.Generic.List<System.Collections.Generic.List<int>> { new System.Collections.Generic.List<int> { -1, 0 }, new System.Collections.Generic.List<int> { -2, 0 } }; var result = sut.NumberOfSpecialNumber(pagesWithProblems); Assert.Equal(0, result); }
[Fact] void TestNullPagesInputThrowsNullReferenceException() { var sut = new Method_id_489(); Assert.Throws<System.NullReferenceException>(() => sut.NumberOfSpecialNumber(null)); }
[Fact] void TestNullProblemListThrowsNullReferenceException() { var sut = new Method_id_489(); var pagesWithProblems = new System.Collections.Generic.List<System.Collections.Generic.List<int>> { null }; Assert.Throws<System.NullReferenceException>(() => sut.NumberOfSpecialNumber(pagesWithProblems)); }

    }
}
