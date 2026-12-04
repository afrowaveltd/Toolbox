using Afrowave.Toolbox.Blackboard.SpectreConsole.FileBrowser;
using Afrowave.Toolbox.Blackboard.Tools.MdView;
using Spectre.Console.Testing;
using Xunit;

namespace Afrowave.Toolbox.Blackboard.Tools.MdView.Tests;

public sealed class MdViewSettingsTests
{
    [Fact]
    public void Missing_settings_use_defaults_without_creating_a_file()
    {
        using var fixture = new Fixture();
        var store = new MdViewSettingsStore(fixture.SettingsPath);
        store.Load();
        Assert.Equal(new MdViewSettings(), store.Current);
        Assert.Null(store.Warning);
        Assert.False(File.Exists(fixture.SettingsPath));
    }

    [Fact]
    public void Saved_settings_round_trip_and_replace_previous_configuration()
    {
        using var fixture = new Fixture();
        var store = new MdViewSettingsStore(fixture.SettingsPath);
        var expected = new MdViewSettings
        {
            Icons = FileBrowserIconMode.On,
            Unicode = MdViewUnicodeMode.On,
            LocalMode = MdViewLocalMode.Native,
            PageRows = 35,
            BrowserPageSize = 20,
            MaximumContentColumns = 100,
            CenterContent = true,
            LongNativeTables = true
        };
        store.Save(new MdViewSettings());
        store.Save(expected);
        var restored = new MdViewSettingsStore(fixture.SettingsPath);
        restored.Load();
        Assert.Equal(expected, restored.Current);
        Assert.Null(restored.Warning);
        Assert.Contains("\"localMode\": \"Native\"", File.ReadAllText(fixture.SettingsPath));
        Assert.Single(Directory.GetFiles(fixture.Root));
    }

    [Theory]
    [InlineData("{")]
    [InlineData("null")]
    [InlineData("{\"icons\": 123}")]
    [InlineData("{\"unicode\": \"Unknown\"}")]
    [InlineData("{\"pageRows\": 129}")]
    [InlineData("{\"browserPageSize\": 2}")]
    [InlineData("{\"maximumContentColumns\": 39}")]
    public void Invalid_settings_are_preserved_and_defaults_are_used(string content)
    {
        using var fixture = new Fixture();
        File.WriteAllText(fixture.SettingsPath, content);
        var store = new MdViewSettingsStore(fixture.SettingsPath);
        store.Load();
        Assert.Equal(new MdViewSettings(), store.Current);
        Assert.NotNull(store.Warning);
        Assert.Equal(content, File.ReadAllText(fixture.SettingsPath));
    }

    [Fact]
    public void Oversized_settings_are_rejected_without_rewriting_them()
    {
        using var fixture = new Fixture();
        var content = new string(' ', 65537);
        File.WriteAllText(fixture.SettingsPath, content);
        var store = new MdViewSettingsStore(fixture.SettingsPath);
        store.Load();
        Assert.NotNull(store.Warning);
        Assert.Equal(new MdViewSettings(), store.Current);
        Assert.Equal(content, File.ReadAllText(fixture.SettingsPath));
    }

    [Fact]
    public void Invalid_save_does_not_replace_current_or_persisted_settings()
    {
        using var fixture = new Fixture();
        var store = new MdViewSettingsStore(fixture.SettingsPath);
        var good = new MdViewSettings { Icons = FileBrowserIconMode.Off };
        store.Save(good);
        var original = File.ReadAllText(fixture.SettingsPath);
        Assert.Throws<ArgumentException>(() => store.Save(good with { PageRows = -1 }));
        Assert.Equal(good, store.Current);
        Assert.Equal(original, File.ReadAllText(fixture.SettingsPath));
    }

    [Fact]
    public void Unicode_off_overrides_rich_icons_and_retains_filter()
    {
        var settings = new MdViewSettings
        {
            Icons = FileBrowserIconMode.On,
            Unicode = MdViewUnicodeMode.Off,
            BrowserPageSize = 20
        };
        var options = settings.BrowserOptions();
        Assert.Equal(FileBrowserIconMode.Off, options.IconMode);
        Assert.Equal(false, options.UnicodeOverride);
        Assert.Equal(20, options.PageSize);
        Assert.True(options.FileFilter!.Allows("README.md", false));
        Assert.False(options.FileFilter.Allows("a.txt", false));
    }

    [Theory]
    [InlineData(0, MdViewSourceKind.Local)]
    [InlineData(1, MdViewSourceKind.SourcePager)]
    [InlineData(2, MdViewSourceKind.FormattedPreview)]
    [InlineData(3, MdViewSourceKind.MixedPreview)]
    public void Local_modes_map_to_real_commands(int mode, MdViewSourceKind kind)
    {
        var settings = new MdViewSettings
        {
            LocalMode = (MdViewLocalMode)mode,
            PageRows = 30,
            MaximumContentColumns = 100,
            CenterContent = true,
            LongNativeTables = true
        };
        var command = settings.LocalCommand("README.md");
        Assert.Equal(kind, command.Kind);
        Assert.Equal(30, command.PageRows);
        Assert.Equal(100, command.MaximumContentColumns);
        Assert.True(command.CenterContent);
        Assert.True(command.LongNativeTables);
        Assert.Equal(kind != MdViewSourceKind.Local, command.ReturnToSourceMenu);
    }

    [Fact]
    public async Task Settings_menu_saves_icon_choice_and_returns_to_main_menu()
    {
        using var fixture = new Fixture();
        var store = new MdViewSettingsStore(fixture.SettingsPath);
        var console = Interactive();
        Down(console, 3);
        console.Input.PushKey(ConsoleKey.Enter); // Settings
        console.Input.PushKey(ConsoleKey.Enter); // icons Auto -> On
        Down(console, 9);
        console.Input.PushKey(ConsoleKey.Enter); // Save and return
        console.Input.PushKey(ConsoleKey.Escape); // exit main menu

        var result = await new MdViewInteractiveSourcePicker(console, store).PickAsync(fixture.Root);
        Assert.Null(result);
        Assert.Equal(FileBrowserIconMode.On, store.Current.Icons);
        var restored = new MdViewSettingsStore(fixture.SettingsPath);
        restored.Load();
        Assert.Equal(store.Current, restored.Current);
        Assert.Contains("MdView settings", console.Output);
    }

    [Fact]
    public async Task Settings_cancel_discards_draft_without_creating_json()
    {
        using var fixture = new Fixture();
        var store = new MdViewSettingsStore(fixture.SettingsPath);
        var console = Interactive();
        Down(console, 3);
        console.Input.PushKey(ConsoleKey.Enter);
        console.Input.PushKey(ConsoleKey.Enter); // change icons
        console.Input.PushKey(ConsoleKey.Escape); // cancel settings
        console.Input.PushKey(ConsoleKey.Escape); // exit main menu
        var result = await new MdViewInteractiveSourcePicker(console, store).PickAsync(fixture.Root);
        Assert.Null(result);
        Assert.Equal(new MdViewSettings(), store.Current);
        Assert.False(File.Exists(fixture.SettingsPath));
    }

    [Fact]
    public async Task Saved_preferences_drive_the_actual_interactive_local_picker()
    {
        using var fixture = new Fixture();
        var file = Path.Combine(fixture.Root, "README.md");
        File.WriteAllText(file, "# Document");
        var store = new MdViewSettingsStore(fixture.SettingsPath);
        store.Save(new MdViewSettings
        {
            Unicode = MdViewUnicodeMode.Off,
            Icons = FileBrowserIconMode.On,
            LocalMode = MdViewLocalMode.Native,
            PageRows = 20,
            MaximumContentColumns = 80
        });
        var console = Interactive();
        console.Input.PushKey(ConsoleKey.Enter);
        console.Input.PushKey(ConsoleKey.Enter);
        var command = await new MdViewInteractiveSourcePicker(console, store).PickAsync(fixture.Root);
        Assert.NotNull(command);
        Assert.Equal(file, command.Value);
        Assert.Equal(MdViewSourceKind.MixedPreview, command.Kind);
        Assert.Equal(20, command.PageRows);
        Assert.Equal(80, command.MaximumContentColumns);
        Assert.False(console.Profile.Capabilities.Unicode);
        Assert.DoesNotContain("📃", console.Output);
    }

    [Fact]
    public async Task Interactive_pager_exit_returns_to_source_menu_without_double_prompt()
    {
        var store = new MdViewSettings { LocalMode = MdViewLocalMode.Preview };
        var console = Interactive();
        var calls = 0;
        var result = await new MdViewSession(console).RunAsync(
            store.LocalCommand("README.md"),
            _ =>
            {
                calls++;
                return Task.FromResult<MdViewCommand?>(null);
            },
            (_, _) => Task.FromResult(new MdViewDisplayResult(0, false)),
            waitForCompletion: true);
        Assert.Equal(0, result);
        Assert.Equal(1, calls);
        Assert.DoesNotContain("Enter: main menu", console.Output);
    }

    private static void Down(TestConsole console, int count)
    {
        for (var i = 0; i < count; i++) console.Input.PushKey(ConsoleKey.DownArrow);
    }

    private static TestConsole Interactive()
    {
        var console = new TestConsole();
        console.Profile.Capabilities.Interactive = true;
        console.Profile.Capabilities.Unicode = true;
        console.Profile.Width = 120;
        return console;
    }

    private sealed class Fixture : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "mdview-settings-" + Guid.NewGuid().ToString("N"));
        public string SettingsPath => Path.Combine(Root, "settings.json");
        public Fixture() => Directory.CreateDirectory(Root);
        public void Dispose() => Directory.Delete(Root, recursive: true);
    }
}
