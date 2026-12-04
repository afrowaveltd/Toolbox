using System.Text.Json;
using System.Text.Json.Serialization;
using Afrowave.Toolbox.Blackboard.SpectreConsole.FileBrowser;
using Spectre.Console;

namespace Afrowave.Toolbox.Blackboard.Tools.MdView;

internal enum MdViewUnicodeMode { Auto, On, Off }
internal enum MdViewLocalMode { Complete, Source, Preview, Native }

internal sealed record MdViewSettings
{
    public MdViewSettings() { }

    public FileBrowserIconMode Icons { get; init; } = FileBrowserIconMode.Auto;
    public MdViewUnicodeMode Unicode { get; init; } = MdViewUnicodeMode.Auto;
    public MdViewLocalMode LocalMode { get; init; } = MdViewLocalMode.Complete;
    public int PageRows { get; init; }
    public int BrowserPageSize { get; init; } = 12;
    public int MaximumContentColumns { get; init; }
    public bool CenterContent { get; init; }
    public bool LongNativeTables { get; init; }

    internal void Validate()
    {
        if (!Enum.IsDefined(Icons) || !Enum.IsDefined(Unicode) || !Enum.IsDefined(LocalMode) ||
            PageRows is < 0 or > 128 || BrowserPageSize is < 3 or > 100)
            throw new ArgumentException("Invalid MdView settings.");
        MdViewMixedContentWidth.Validate(MaximumContentColumns);
    }

    internal bool? UnicodeOverride => Unicode switch
    {
        MdViewUnicodeMode.On => true,
        MdViewUnicodeMode.Off => false,
        _ => null
    };

    internal SpectreFileBrowserOptions BrowserOptions() => new()
    {
        IconMode = Unicode == MdViewUnicodeMode.Off ? FileBrowserIconMode.Off : Icons,
        UnicodeOverride = UnicodeOverride,
        PageSize = BrowserPageSize,
        FileFilter = new FileBrowserFileFilter(
            nameMatcher: new FileBrowserNameMatcher("*.md;*.markdown"))
    };

    internal MdViewCommand LocalCommand(string path)
    {
        var kind = LocalMode switch
        {
            MdViewLocalMode.Source => MdViewSourceKind.SourcePager,
            MdViewLocalMode.Preview => MdViewSourceKind.FormattedPreview,
            MdViewLocalMode.Native => MdViewSourceKind.MixedPreview,
            _ => MdViewSourceKind.Local
        };
        return new MdViewCommand(kind, path)
        {
            PageRows = PageRows,
            MaximumContentColumns = MaximumContentColumns,
            CenterContent = CenterContent,
            LongNativeTables = LongNativeTables,
            ReturnToSourceMenu = kind != MdViewSourceKind.Local
        };
    }
}

// One application session, explicit save only. No configuration is loaded
// from the current working directory or the executable directory.
internal sealed class MdViewSettingsStore
{
    private const int MaxBytes = 64 * 1024;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    internal MdViewSettingsStore(string? path = null)
    {
        Path = path;
    }

    internal string? Path { get; }
    internal MdViewSettings Current { get; private set; } = new();
    internal string? Warning { get; private set; }

    internal static string DefaultPath()
    {
        string root;
        if (OperatingSystem.IsWindows())
            root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        else if (OperatingSystem.IsMacOS())
            root = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Library", "Application Support");
        else
        {
            var xdg = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
            root = !string.IsNullOrWhiteSpace(xdg) && System.IO.Path.IsPathFullyQualified(xdg)
                ? xdg
                : System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config");
        }

        if (string.IsNullOrWhiteSpace(root) || !System.IO.Path.IsPathFullyQualified(root))
            throw new InvalidOperationException("No absolute per-user configuration directory is available.");
        return System.IO.Path.Combine(root, OperatingSystem.IsWindows() || OperatingSystem.IsMacOS()
            ? "Afrowave" : "afrowave", "mdview", "settings.json");
    }

    internal void Load()
    {
        if (Path is null) return;
        Current = new();
        Warning = null;
        try
        {
            using var stream = new FileStream(Path, FileMode.Open, FileAccess.Read,
                FileShare.Read | FileShare.Delete);
            if (stream.Length > MaxBytes)
                throw new InvalidDataException("Settings exceed 64 KiB.");
            // Bound even a file that grows after opening.
            var buffer = new byte[MaxBytes + 1];
            var count = stream.ReadAtLeast(buffer, buffer.Length, throwIfEndOfStream: false);
            if (count > MaxBytes)
                throw new InvalidDataException("Settings exceed 64 KiB.");
            var value = JsonSerializer.Deserialize<MdViewSettings>(
                buffer.AsSpan(0, count), JsonOptions)
                ?? throw new JsonException("Settings must be a JSON object.");
            value.Validate();
            Current = value;
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            // Missing configuration is normal on first start.
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
            or InvalidDataException or JsonException or ArgumentException or System.Security.SecurityException)
        {
            Warning = "Unable to load settings; defaults used: " + ex.Message;
        }
    }

    internal void Save(MdViewSettings value)
    {
        value.Validate();
        if (Path is not null)
        {
            var directory = System.IO.Path.GetDirectoryName(Path)
                ?? throw new InvalidOperationException("Settings directory is missing.");
            Directory.CreateDirectory(directory);
            var temporary = System.IO.Path.Combine(directory,
                ".settings-" + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (var stream = new FileStream(temporary, FileMode.CreateNew,
                    FileAccess.Write, FileShare.None))
                {
                    JsonSerializer.Serialize(stream, value, JsonOptions);
                    stream.Flush(flushToDisk: true);
                }
                File.Move(temporary, Path, overwrite: true);
            }
            finally
            {
                try { File.Delete(temporary); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
        }
        Current = value;
        Warning = null;
    }
}
