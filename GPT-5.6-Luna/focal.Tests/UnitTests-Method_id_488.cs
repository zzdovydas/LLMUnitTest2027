using Xunit;

namespace focal.Tests
{
    public class Method_id_488Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyChapterArrayLeavesPagesUnchanged() { var sut = new Method_id_488(); var pages = new System.Collections.Generic.List<System.Collections.Generic.List<int>>(); var chapterCounts = new int[0]; sut.AddingProblemsToEachPage(pages, 2, chapterCounts); Assert.Empty(pages); }
[Fact] void TestZeroAndNegativeChapterCountsAreSkipped() { var sut = new Method_id_488(); var pages = new System.Collections.Generic.List<System.Collections.Generic.List<int>>(); var chapterCounts = new[] { 0, -2, 0 }; sut.AddingProblemsToEachPage(pages, 2, chapterCounts); Assert.Empty(pages); }
[Fact] void TestPartialPageAndFullPagesAreGenerated() { var sut = new Method_id_488(); var pages = new System.Collections.Generic.List<System.Collections.Generic.List<int>>(); var chapterCounts = new[] { 5 }; sut.AddingProblemsToEachPage(pages, 2, chapterCounts); Assert.Equal(3, pages.Count); Assert.Equal(new[] { 1, 2 }, pages[0]); Assert.Equal(new[] { 3, 4 }, pages[1]); Assert.Equal(new[] { 5 }, pages[2]); }
[Fact] void TestExactMultipleDoesNotAddAnEmptyPage() { var sut = new Method_id_488(); var pages = new System.Collections.Generic.List<System.Collections.Generic.List<int>>(); var chapterCounts = new[] { 4 }; sut.AddingProblemsToEachPage(pages, 2, chapterCounts); Assert.Equal(2, pages.Count); Assert.Equal(new[] { 1, 2 }, pages[0]); Assert.Equal(new[] { 3, 4 }, pages[1]); }
[Fact] void TestOneProblemPerPageCreatesIndividualPages() { var sut = new Method_id_488(); var pages = new System.Collections.Generic.List<System.Collections.Generic.List<int>>(); var chapterCounts = new[] { 3 }; sut.AddingProblemsToEachPage(pages, 1, chapterCounts); Assert.Equal(3, pages.Count); Assert.Equal(new[] { 1 }, pages[0]); Assert.Equal(new[] { 2 }, pages[1]); Assert.Equal(new[] { 3 }, pages[2]); }
[Fact] void TestMultipleChaptersResetProblemNumbering() { var sut = new Method_id_488(); var pages = new System.Collections.Generic.List<System.Collections.Generic.List<int>>(); var chapterCounts = new[] { 4, 0, 2 }; sut.AddingProblemsToEachPage(pages, 3, chapterCounts); Assert.Equal(3, pages.Count); Assert.Equal(new[] { 1, 2, 3 }, pages[0]); Assert.Equal(new[] { 4 }, pages[1]); Assert.Equal(new[] { 1, 2 }, pages[2]); }
[Fact] void TestMaximumGreaterThanChapterCountCreatesOnePartialPage() { var sut = new Method_id_488(); var pages = new System.Collections.Generic.List<System.Collections.Generic.List<int>>(); var chapterCounts = new[] { 2 }; sut.AddingProblemsToEachPage(pages, 5, chapterCounts); Assert.Single(pages); Assert.Equal(new[] { 1, 2 }, pages[0]); }
[Fact] void TestZeroMaximumCreatesOnePageWithAllProblems() { var sut = new Method_id_488(); var pages = new System.Collections.Generic.List<System.Collections.Generic.List<int>>(); var chapterCounts = new[] { 3 }; sut.AddingProblemsToEachPage(pages, 0, chapterCounts); Assert.Single(pages); Assert.Equal(new[] { 1, 2, 3 }, pages[0]); }
[Fact] void TestNegativeMaximumCreatesOnePageWithAllProblems() { var sut = new Method_id_488(); var pages = new System.Collections.Generic.List<System.Collections.Generic.List<int>>(); var chapterCounts = new[] { 3 }; sut.AddingProblemsToEachPage(pages, -1, chapterCounts); Assert.Single(pages); Assert.Equal(new[] { 1, 2, 3 }, pages[0]); }
[Fact] void TestExistingPagesArePreservedBeforeNewPages() { var sut = new Method_id_488(); var pages = new System.Collections.Generic.List<System.Collections.Generic.List<int>> { new System.Collections.Generic.List<int> { 99, 100 } }; var chapterCounts = new[] { 2 }; sut.AddingProblemsToEachPage(pages, 2, chapterCounts); Assert.Equal(2, pages.Count); Assert.Equal(new[] { 99, 100 }, pages[0]); Assert.Equal(new[] { 1, 2 }, pages[1]); }
[Fact] void TestNullChapterArrayThrowsNullReferenceException() { var sut = new Method_id_488(); var pages = new System.Collections.Generic.List<System.Collections.Generic.List<int>>(); Assert.Throws<System.NullReferenceException>(() => sut.AddingProblemsToEachPage(pages, 2, null)); }
[Fact] void TestNullPagesCollectionThrowsNullReferenceExceptionWhenAdding() { var sut = new Method_id_488(); Assert.Throws<System.NullReferenceException>(() => sut.AddingProblemsToEachPage(null, 2, new[] { 1 })); }

    }
}
