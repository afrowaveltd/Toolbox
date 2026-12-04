using Spectre.Console;

namespace Afrowave.Toolbox.Blackboard.Tools.MdView;

internal sealed class MdViewSettingsMenu(IAnsiConsole console, MdViewSettingsStore store)
{
    internal async Task EditAsync(CancellationToken token)
    {
        var draft = store.Current;
        string? feedback = store.Warning;
        while (true)
        {
            token.ThrowIfCancellationRequested();
            console.Clear();
            console.Write(new Text("MdView settings" + Environment.NewLine));
            console.Write(new Text((store.Path ?? "Session settings") + Environment.NewLine));
            if (feedback is not null)
            {
                console.Write(new Text(feedback + Environment.NewLine));
                feedback = null;
            }

            var choices = new[]
            {
                "File icons: " + draft.Icons,
                "Unicode terminal: " + draft.Unicode,
                "Local document mode: " + draft.LocalMode,
                "Document page rows: " + Auto(draft.PageRows),
                "File menu page size: " + draft.BrowserPageSize,
                "Native preview max columns: " + Auto(draft.MaximumContentColumns),
                "Native preview center content: " + OnOff(draft.CenterContent),
                "Native preview long tables: " + OnOff(draft.LongNativeTables),
                "Restore defaults (not saved yet)",
                "Save and return",
                "Cancel"
            };
            var selected = await new SelectionPrompt<string>()
                .Title("Change a setting (Enter)")
                .PageSize(12).AddChoices(choices).AddCancelResult(choices[^1])
                .ShowAsync(console, token);

            switch (Array.IndexOf(choices, selected))
            {
                case 0: draft = draft with { Icons = Next(draft.Icons) }; break;
                case 1: draft = draft with { Unicode = Next(draft.Unicode) }; break;
                case 2: draft = draft with { LocalMode = Next(draft.LocalMode) }; break;
                case 3:
                    draft = draft with { PageRows = await NumberAsync(
                        "Rows: 0 = automatic (raw source: 24), 1-128", draft.PageRows,
                        n => n is >= 0 and <= 128, token) };
                    break;
                case 4:
                    draft = draft with { BrowserPageSize = await NumberAsync(
                        "File menu rows: 3-100", draft.BrowserPageSize,
                        n => n is >= 3 and <= 100, token) };
                    break;
                case 5:
                    draft = draft with { MaximumContentColumns = await NumberAsync(
                        "Width: 0 = automatic, 40-4096", draft.MaximumContentColumns,
                        n => n == 0 || n is >= 40 and <= 4096, token) };
                    break;
                case 6: draft = draft with { CenterContent = !draft.CenterContent }; break;
                case 7: draft = draft with { LongNativeTables = !draft.LongNativeTables }; break;
                case 8: draft = new MdViewSettings(); break;
                case 9:
                    try
                    {
                        token.ThrowIfCancellationRequested();
                        store.Save(draft);
                        return;
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                        or ArgumentException or InvalidOperationException or System.Security.SecurityException)
                    {
                        feedback = "Unable to save settings: " + ex.Message;
                    }
                    break;
                default: return;
            }
        }
    }

    private async Task<int> NumberAsync(string title, int current, Func<int, bool> valid,
        CancellationToken token)
    {
        while (true)
        {
            var input = await new TextPrompt<string>(title + " (empty = cancel): ")
                .AllowEmpty().ShowAsync(console, token);
            if (string.IsNullOrWhiteSpace(input)) return current;
            if (int.TryParse(input, System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out var number) && valid(number))
                return number;
            console.Write(new Text("Invalid value." + Environment.NewLine));
        }
    }

    private static string Auto(int value) => value == 0 ? "Auto" : value.ToString(
        System.Globalization.CultureInfo.InvariantCulture);
    private static string OnOff(bool value) => value ? "On" : "Off";

    private static T Next<T>(T current) where T : struct, Enum
    {
        var values = Enum.GetValues<T>();
        return values[(Array.IndexOf(values, current) + 1) % values.Length];
    }
}
