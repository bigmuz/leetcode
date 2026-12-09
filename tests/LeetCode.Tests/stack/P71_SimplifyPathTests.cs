namespace LeetCode.Tests;

public class P71_SimplifyPathTests
{
    [Theory]
    // Examples from the problem
    [InlineData("/home/", "/home")]
    [InlineData("/home//foo/", "/home/foo")]
    [InlineData("/home/user/Documents/../Pictures", "/home/user/Pictures")]
    [InlineData("/../", "/")]
    [InlineData("/.../a/../b/c/../d/./", "/.../b/d")]
    // Root and slashes only
    [InlineData("/", "/")]
    [InlineData("//", "/")]
    [InlineData("///", "/")]
    // Single directory
    [InlineData("/a", "/a")]
    [InlineData("/a/", "/a")]
    [InlineData("/a//", "/a")]
    // Multiple directories
    [InlineData("/a/b/c", "/a/b/c")]
    [InlineData("/a//b///c", "/a/b/c")]
    [InlineData("/a_b/1_2", "/a_b/1_2")]
    // Current directory (.)
    [InlineData("/.", "/")]
    [InlineData("/./", "/")]
    [InlineData("/a/./b", "/a/b")]
    [InlineData("/a/./././b", "/a/b")]
    // Parent directory (..)
    [InlineData("/..", "/")]
    [InlineData("/../..", "/")]
    [InlineData("/../../a", "/a")]
    [InlineData("/a/..", "/")]
    [InlineData("/a/b/..", "/a")]
    [InlineData("/a/b/../..", "/")]
    [InlineData("/a/b/../../..", "/")]
    [InlineData("/a/../b", "/b")]
    [InlineData("/a/b/../c", "/a/c")]
    [InlineData("/a/b/c/../../d", "/a/d")]
    [InlineData("/a/b/c/../../../..", "/")]
    [InlineData("/home/../../..", "/")]
    // Mixed
    [InlineData("/a//..//b", "/b")]
    [InlineData("/a/b/./../c/", "/a/c")]
    // Dots that are valid names, not . or ..
    [InlineData("/...", "/...")]
    [InlineData("/....", "/....")]
    [InlineData("/.a", "/.a")]
    [InlineData("/..a", "/..a")]
    [InlineData("/a.", "/a.")]
    [InlineData("/a..", "/a..")]
    [InlineData("/a/...", "/a/...")]
    [InlineData("/.../..", "/")]
    [InlineData("/.hidden/file.txt", "/.hidden/file.txt")]
    public void SimplifyPath_ReturnsExpected(string path, string expected)
    {
        var sol = new P71.Solution();

        Assert.Equal(expected, sol.SimplifyPath(path));
    }

    [Fact]
    public void SimplifyPath_MaxSize_AlreadyCanonical()
    {
        // "/a" x 1500 = 3,000 characters
        string path = string.Concat(Enumerable.Repeat("/a", 1_500));

        Assert.Equal(path, new P71.Solution().SimplifyPath(path));
    }

    [Fact]
    public void SimplifyPath_MaxSize_AllSlashes()
    {
        Assert.Equal("/", new P71.Solution().SimplifyPath(new string('/', 3_000)));
    }

    [Fact]
    public void SimplifyPath_MaxSize_EveryDirectoryPoppedImmediately()
    {
        // "/a/.." x 600 = 3,000 characters
        string path = string.Concat(Enumerable.Repeat("/a/..", 600));

        Assert.Equal("/", new P71.Solution().SimplifyPath(path));
    }

    [Fact]
    public void SimplifyPath_MaxSize_PartiallyPopped()
    {
        // "/a" x 1000 then "/.." x 333 = 2,999 characters, leaving 667 directories
        string path = string.Concat(Enumerable.Repeat("/a", 1_000))
                    + string.Concat(Enumerable.Repeat("/..", 333));
        string expected = string.Concat(Enumerable.Repeat("/a", 667));

        Assert.Equal(expected, new P71.Solution().SimplifyPath(path));
    }

    [Fact]
    public void SimplifyPath_RandomPaths_MatchReference()
    {
        // Reference: split on '/', then simulate with a list
        var rng = new Random(12345);
        var sol = new P71.Solution();
        string[] tokens = ["", ".", "..", "...", "a", "b", "c", ".a", "a."];

        for (int round = 0; round < 1000; round++)
        {
            int n = rng.Next(0, 15);
            string path = "/" + string.Join("/", Enumerable.Range(0, n).Select(_ => tokens[rng.Next(tokens.Length)]));

            var dirs = new List<string>();
            foreach (string part in path.Split('/'))
            {
                if (part == "" || part == ".")
                {
                    continue;
                }

                if (part == "..")
                {
                    if (dirs.Count > 0) dirs.RemoveAt(dirs.Count - 1);
                }
                else
                {
                    dirs.Add(part);
                }
            }

            string expected = "/" + string.Join("/", dirs);

            Assert.Equal(expected, sol.SimplifyPath(path));
        }
    }
}