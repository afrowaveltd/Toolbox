using Afrowave.Toolbox.Blackboard.SpectreConsole.FileBrowser;
using Spectre.Console.Testing;
using Xunit;

namespace Afrowave.Toolbox.Blackboard.SpectreConsole.FileBrowser.Tests;

public sealed class FileBrowserDriveSelectionTests
{
    [Fact]
    public async Task Switches_drive_and_preserves_markdown_filter_and_process_directory()
    {
        var console = Interactive();
        OpenDriveMenu(console);
        console.Input.PushKey(ConsoleKey.DownArrow); // D:\
        console.Input.PushKey(ConsoleKey.Enter);
        console.Input.PushKey(ConsoleKey.Enter); // README.md, not the excluded a.txt
        var cwd = Environment.CurrentDirectory;
        var source = new TestDriveSource();

        var result = await Pick(source, console);
        Assert.Equal(@"D:\README.md", result.Location?.Value);
        Assert.Equal(cwd, Environment.CurrentDirectory);
        Assert.Contains("Change drive", console.Output);
        Assert.Contains("Choose a drive", console.Output);
        Assert.DoesNotContain("a.txt", console.Output);
        Assert.DoesNotContain(@"C:\", source.Listed);
    }

    [Fact]
    public async Task Escape_from_drive_menu_preserves_original_folder()
    {
        var console = Interactive();
        OpenDriveMenu(console);
        console.Input.PushKey(ConsoleKey.Escape);
        console.Input.PushKey(ConsoleKey.Enter); // original.md
        var source = new TestDriveSource();

        var result = await Pick(source, console);
        Assert.Equal(@"C:\docs\original.md", result.Location?.Value);
        Assert.All(source.Listed, path => Assert.Equal(@"C:\docs", path));
    }

    [Fact]
    public async Task Unavailable_drive_does_not_change_original_folder()
    {
        var console = Interactive();
        OpenDriveMenu(console);
        console.Input.PushKey(ConsoleKey.DownArrow);
        console.Input.PushKey(ConsoleKey.Enter);
        console.Input.PushKey(ConsoleKey.Enter);
        var source = new TestDriveSource { Unavailable = true };

        var result = await Pick(source, console);
        Assert.Equal(@"C:\docs\original.md", result.Location?.Value);
        Assert.Contains("Unable to list directory", console.Output);
        Assert.Contains(@"D:\", source.Listed);
        Assert.Equal(@"C:\docs", source.Listed[^1]);
    }

    [Fact]
    public async Task Directory_mode_can_select_the_new_drive_root()
    {
        var console = Interactive();
        // No visible files in directory mode: Parent, Select, Search, Tree, Filter, Change.
        OpenDriveMenu(console);
        console.Input.PushKey(ConsoleKey.DownArrow);
        console.Input.PushKey(ConsoleKey.Enter);
        console.Input.PushKey(ConsoleKey.DownArrow); // Select current folder
        console.Input.PushKey(ConsoleKey.Enter);

        var result = await Pick(new TestDriveSource(), console, FileBrowserPickMode.Directory);
        Assert.True(result.IsDirectory);
        Assert.Equal(@"D:\", result.Location?.Value);
    }

    [Fact]
    public async Task Unsupported_source_does_not_show_drive_action()
    {
        var console = Interactive();
        console.Input.PushKey(ConsoleKey.Escape);
        var result = await Pick(new TestDriveSource { SupportsDriveSelection = false }, console);
        Assert.False(result.IsSelected);
        Assert.DoesNotContain("Change drive", console.Output);
    }

    [Fact]
    public async Task Empty_drive_catalog_preserves_original_folder()
    {
        var console = Interactive();
        OpenDriveMenu(console);
        console.Input.PushKey(ConsoleKey.Enter); // no submenu, original.md
        var result = await Pick(new TestDriveSource { Empty = true }, console);
        Assert.Equal(@"C:\docs\original.md", result.Location?.Value);
        Assert.Contains("No drives available", console.Output);
    }

    [Fact]
    public async Task Local_source_exposes_real_drive_roots_only_on_windows()
    {
        var source = new FileBrowserLocalSource();
        var roots = await source.GetDriveRootsAsync();
        Assert.Equal(OperatingSystem.IsWindows(), source.SupportsDriveSelection);
        if (OperatingSystem.IsWindows())
        {
            Assert.NotEmpty(roots);
            Assert.All(roots, root =>
            {
                Assert.Equal(source.Id, root.SourceId);
                Assert.True(Path.IsPathFullyQualified(root.Value));
                Assert.Equal(Path.GetPathRoot(root.Value), root.Value);
            });
        }
        else
            Assert.Empty(roots);
    }

    private static void OpenDriveMenu(TestConsole console)
    {
        for (var i = 0; i < 5; i++)
            console.Input.PushKey(ConsoleKey.DownArrow);
        console.Input.PushKey(ConsoleKey.Enter);
    }

    private static TestConsole Interactive()
    {
        var console = new TestConsole();
        console.Profile.Capabilities.Interactive = true;
        console.Profile.Capabilities.Unicode = true;
        console.Profile.Width = 120;
        return console;
    }

    private static Task<FileBrowserPickResult> Pick(
        TestDriveSource source, TestConsole console, FileBrowserPickMode mode = FileBrowserPickMode.File)
        => new SpectreFileBrowser(source, console).PickAsync(
            new FileBrowserLocation(source.Id, @"C:\docs"), mode,
            new SpectreFileBrowserOptions
            {
                IconMode = FileBrowserIconMode.Off,
                FileFilter = new FileBrowserFileFilter(
                    nameMatcher: new FileBrowserNameMatcher("*.md;*.markdown"))
            });

    private sealed class TestDriveSource : IFileBrowserDriveSource
    {
        public string Id => "test-drives";
        public bool IsCaseSensitive => false;
        public bool SupportsDriveSelection { get; init; } = true;
        public bool Unavailable { get; init; }
        public bool Empty { get; init; }
        public List<string> Listed { get; } = [];

        public Task<IReadOnlyList<FileBrowserLocation>> GetDriveRootsAsync(
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<IReadOnlyList<FileBrowserLocation>>(
                Empty ? [] : [new(Id, @"C:\"), new(Id, @"D:\")]);
        }

        public Task<IReadOnlyList<FileBrowserSourceEntry>> ListAsync(
            FileBrowserLocation directory, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Listed.Add(directory.Value);
            if (directory.Value == @"D:\" && Unavailable)
                throw new IOException("Drive disconnected");
            IReadOnlyList<FileBrowserSourceEntry> entries = directory.Value switch
            {
                @"C:\docs" => [new("original.md", new(Id, @"C:\docs\original.md"), false)],
                @"D:\" => [new("a.txt", new(Id, @"D:\a.txt"), false),
                    new("README.md", new(Id, @"D:\README.md"), false)],
                _ => []
            };
            return Task.FromResult(entries);
        }

        public Task<FileBrowserLocation?> GetParentAsync(
            FileBrowserLocation directory, CancellationToken cancellationToken = default)
            => Task.FromResult<FileBrowserLocation?>(null);
    }
}
