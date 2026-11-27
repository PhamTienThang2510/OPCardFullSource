namespace GameProto.Core.Tests;

/// <summary>
/// The Unity client compiles a byte-identical copy of GameProto.Core and of Configs/
/// (made by tools/sync-client.mjs). These tests fail when a copy drifts from its source.
/// </summary>
public class SharedCopyTests
{
    private static string Root => TestConfigs.RepoRoot;

    private static void AssertMirrored(string src, string dst, string pattern)
    {
        Assert.True(Directory.Exists(dst), $"{dst} missing; run `node tools/sync-client.mjs`.");
        var srcFiles = Directory.GetFiles(src, pattern, SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}") &&
                        !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"))
            .Select(f => Path.GetRelativePath(src, f)).OrderBy(f => f).ToList();
        var dstFiles = Directory.GetFiles(dst, pattern, SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(dst, f)).OrderBy(f => f).ToList();

        Assert.Equal(srcFiles, dstFiles);
        foreach (var rel in srcFiles)
            Assert.True(File.ReadAllBytes(Path.Combine(src, rel)).SequenceEqual(File.ReadAllBytes(Path.Combine(dst, rel))),
                $"{rel} differs between {src} and {dst}; run `node tools/sync-client.mjs`.");
    }

    [Fact]
    public void UnitySharedCode_MatchesCore() =>
        AssertMirrored(Path.Combine(Root, "Server", "src", "GameProto.Core"),
            Path.Combine(Root, "UnityProject", "Assets", "_Game", "Scripts", "Shared"), "*.cs");

    [Fact]
    public void UnityStreamingConfigs_MatchConfigs() =>
        AssertMirrored(Path.Combine(Root, "Configs"),
            Path.Combine(Root, "UnityProject", "Assets", "StreamingAssets", "Configs"), "*.json");
}
