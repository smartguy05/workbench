using NSubstitute;
using Workbench.Core.Enums;
using Workbench.Core.Interfaces;
using Workbench.ViewModels;

namespace Workbench.ViewModels.Tests;

public class TerminalSplitViewModelTests
{
    private static TerminalSessionViewModel CreateSession()
    {
        var ts = Substitute.For<ITerminalService>();
        var cd = Substitute.For<IClaudeCodeDetector>();
        return new TerminalSessionViewModel(ts, cd);
    }

    [Fact]
    public void CreateLeaf_IsLeafWithSession()
    {
        var session = CreateSession();
        var split = TerminalSplitViewModel.CreateLeaf(session);

        Assert.True(split.IsLeaf);
        Assert.Same(session, split.Session);
        Assert.Null(split.First);
        Assert.Null(split.Second);
    }

    [Fact]
    public void Split_CreatesNodeWithTwoLeaves()
    {
        var s1 = CreateSession();
        var s2 = CreateSession();
        var split = TerminalSplitViewModel.CreateLeaf(s1);

        split.Split(SplitOrientation.Horizontal, s2);

        Assert.False(split.IsLeaf);
        Assert.Null(split.Session);
        Assert.NotNull(split.First);
        Assert.NotNull(split.Second);
        Assert.True(split.First!.IsLeaf);
        Assert.True(split.Second!.IsLeaf);
        Assert.Same(s1, split.First.Session);
        Assert.Same(s2, split.Second.Session);
        Assert.Equal(SplitOrientation.Horizontal, split.Orientation);
        Assert.Equal(0.5, split.SplitRatio);
    }

    [Fact]
    public void Split_OnNonLeaf_DoesNothing()
    {
        var s1 = CreateSession();
        var s2 = CreateSession();
        var s3 = CreateSession();
        var split = TerminalSplitViewModel.CreateLeaf(s1);
        split.Split(SplitOrientation.Horizontal, s2);

        split.Split(SplitOrientation.Vertical, s3);

        // Should still be the same structure
        Assert.False(split.IsLeaf);
        Assert.Same(s1, split.First!.Session);
        Assert.Same(s2, split.Second!.Session);
    }

    [Fact]
    public void TryClose_LeafSession_ReturnsTrue()
    {
        var session = CreateSession();
        var split = TerminalSplitViewModel.CreateLeaf(session);

        Assert.True(split.TryClose(session));
    }

    [Fact]
    public void TryClose_UnrelatedSession_ReturnsFalse()
    {
        var s1 = CreateSession();
        var s2 = CreateSession();
        var split = TerminalSplitViewModel.CreateLeaf(s1);

        Assert.False(split.TryClose(s2));
    }

    [Fact]
    public void TryClose_FirstChild_PromotesSecond()
    {
        var s1 = CreateSession();
        var s2 = CreateSession();
        var split = TerminalSplitViewModel.CreateLeaf(s1);
        split.Split(SplitOrientation.Horizontal, s2);

        var result = split.TryClose(s1);

        Assert.True(result);
        Assert.True(split.IsLeaf);
        Assert.Same(s2, split.Session);
    }

    [Fact]
    public void TryClose_SecondChild_PromotesFirst()
    {
        var s1 = CreateSession();
        var s2 = CreateSession();
        var split = TerminalSplitViewModel.CreateLeaf(s1);
        split.Split(SplitOrientation.Horizontal, s2);

        var result = split.TryClose(s2);

        Assert.True(result);
        Assert.True(split.IsLeaf);
        Assert.Same(s1, split.Session);
    }

    [Fact]
    public void TryClose_NestedSplit_ClosesCorrectly()
    {
        var s1 = CreateSession();
        var s2 = CreateSession();
        var s3 = CreateSession();

        var split = TerminalSplitViewModel.CreateLeaf(s1);
        split.Split(SplitOrientation.Horizontal, s2);
        // Now split the first child vertically
        split.First!.Split(SplitOrientation.Vertical, s3);

        // Close s1 (nested in First.First)
        var result = split.TryClose(s1);

        Assert.True(result);
        // First should now be promoted to s3
        Assert.True(split.First.IsLeaf);
        Assert.Same(s3, split.First.Session);
    }

    [Fact]
    public void GetAllTerminals_Leaf_ReturnsSingleSession()
    {
        var session = CreateSession();
        var split = TerminalSplitViewModel.CreateLeaf(session);

        var terminals = split.GetAllTerminals().ToList();

        Assert.Single(terminals);
        Assert.Same(session, terminals[0]);
    }

    [Fact]
    public void GetAllTerminals_Split_ReturnsBothSessions()
    {
        var s1 = CreateSession();
        var s2 = CreateSession();
        var split = TerminalSplitViewModel.CreateLeaf(s1);
        split.Split(SplitOrientation.Horizontal, s2);

        var terminals = split.GetAllTerminals().ToList();

        Assert.Equal(2, terminals.Count);
        Assert.Contains(s1, terminals);
        Assert.Contains(s2, terminals);
    }

    [Fact]
    public void GetAllTerminals_DeepNesting_ReturnsAll()
    {
        var s1 = CreateSession();
        var s2 = CreateSession();
        var s3 = CreateSession();
        var s4 = CreateSession();

        var split = TerminalSplitViewModel.CreateLeaf(s1);
        split.Split(SplitOrientation.Horizontal, s2);
        split.First!.Split(SplitOrientation.Vertical, s3);
        split.Second!.Split(SplitOrientation.Vertical, s4);

        var terminals = split.GetAllTerminals().ToList();

        Assert.Equal(4, terminals.Count);
    }
}
