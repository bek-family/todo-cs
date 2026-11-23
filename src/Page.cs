// The page: its parts, found once in its markup (ui/main.html), and the
// tasks shown on it, a row each, made again as they change. A row's check
// and words tick it off; its cross, or a swipe either way, deletes it.

using PhoneAppWorld.wit.Imports.bek.host.v1_2_0;
using static Todo.Words;

namespace Todo;

public sealed class Page
{
    /// <summary>Each filter's words when it shows nothing: what it is, and what to do.</summary>
    private static readonly Dictionary<Filter, (string Title, string Hint)> Empty = new()
    {
        [Filter.All] = ("todo-empty", "todo-empty-hint"),
        [Filter.Active] = ("todo-nothing-active", "todo-nothing-active-hint"),
        [Filter.Done] = ("todo-nothing-done", "todo-nothing-done-hint"),
    };

    private readonly uint _list;
    private readonly uint _count;
    private readonly uint _empty;
    private readonly uint _emptyTitle;
    private readonly uint _emptyHint;
    private readonly uint _notice;
    private readonly uint _noticeWords;

    public Page(uint root)
    {
        Field = One(root, "#new");
        Filters = IDomImports.QueryAll(root, "x-chip").ToDictionary(
            chip => Enum.Parse<Filter>(IDomImports.GetAttribute(chip, "data-filter") ?? "", true));
        _count = One(root, "#count");
        _list = One(root, "#list");
        _empty = One(root, "#empty");
        _emptyTitle = One(root, "#empty-title");
        _emptyHint = One(root, "#empty-hint");
        Clear = One(root, "#clear");
        _notice = One(root, "#notice");
        _noticeWords = One(root, "#notice-words");
        Undo = One(root, "#undo");
        IDomImports.Listen(Field, "submit");
        foreach (var control in Filters.Values.Append(Clear).Append(Undo))
        {
            IDomImports.Listen(control, "click");
        }
    }

    public uint Field { get; }

    public Dictionary<Filter, uint> Filters { get; }

    public uint Clear { get; }

    public uint Undo { get; }

    /// <summary>The rows shown: which task each row ticks off, and each cross deletes.</summary>
    public Dictionary<uint, int> Toggles { get; } = [];

    public Dictionary<uint, int> Removes { get; } = [];

    /// <summary>
    /// <paramref name="tasks"/> as the filter <paramref name="which"/> shows them.
    /// </summary>
    public void Show(Tasks tasks, Filter which)
    {
        foreach (var row in IDomImports.Children(_list))
        {
            IDomImports.Release(row);
        }
        Toggles.Clear();
        Removes.Clear();
        var shown = tasks.Shown(which);
        foreach (var task in shown)
        {
            IDomImports.AppendChild(_list, Row(task));
        }
        foreach (var (filter, chip) in Filters)
        {
            IDomImports.ToggleClass(chip, "selected", filter == which);
        }
        IDomImports.SetText(_count, T("todo-left", tasks.Left));
        Hide(_count, tasks.All.Count == 0);
        Hide(_list, shown.Count == 0);
        Hide(_empty, shown.Count > 0);
        IDomImports.SetText(_emptyTitle, T(Empty[which].Title));
        IDomImports.SetText(_emptyHint, T(Empty[which].Hint));
        Hide(Clear, tasks.DoneCount == 0);
    }

    /// <summary>
    /// The snackbar saying <paramref name="words"/>, with Undo; or gone, for none.
    /// </summary>
    public void Say(string? words)
    {
        Hide(_notice, words is null);
        if (words is not null)
        {
            IDomImports.SetText(_noticeWords, words);
        }
    }

    /// <summary>A task's row: its check, its words, and its cross.</summary>
    private uint Row(TaskItem task)
    {
        var row = Element("x-row", task.Done ? ["task", "done"] : ["task"]);
        var glyph = task.Done ? "check_circle" : "radio_button_unchecked";
        var check = Element("x-icon", ["check"], glyph);
        var mark = task.Done ? "todo-mark-undone" : "todo-mark-done";
        IDomImports.SetAttribute(check, "aria-label", T(mark));
        var text = Element("x-text", []);
        IDomImports.AppendChild(text, Element("b", [], task.Words));
        var remove = Element("x-icon", ["remove"], "close");
        IDomImports.SetAttribute(remove, "aria-label", T("todo-delete"));
        foreach (var part in new[] { check, text, remove })
        {
            IDomImports.AppendChild(row, part);
        }
        IDomImports.Listen(row, "click");
        IDomImports.Listen(row, "swipe");
        IDomImports.Listen(remove, "click");
        Toggles[row] = task.Number;
        Removes[remove] = task.Number;
        return row;
    }

    /// <summary>
    /// The element <paramref name="selector"/> names under <paramref name="scope"/>.
    /// </summary>
    private static uint One(uint scope, string selector) =>
        IDomImports.QueryAll(scope, selector) is [var first, ..]
            ? first
            : throw new InvalidOperationException($"ui/main.html has no {selector}");

    /// <summary>
    /// A new element of <paramref name="tag"/>, of <paramref name="classes"/>, saying <paramref
    /// name="words"/>.
    /// </summary>
    private static uint Element(string tag, string[] classes, string? words = null)
    {
        var made = IDomImports.CreateElement(tag);
        foreach (var name in classes)
        {
            IDomImports.ToggleClass(made, name, true);
        }
        if (words is not null)
        {
            IDomImports.SetText(made, words);
        }
        return made;
    }

    private static void Hide(uint item, bool hidden)
    {
        if (hidden)
        {
            IDomImports.SetAttribute(item, "hidden", "");
        }
        else
        {
            IDomImports.RemoveAttribute(item, "hidden");
        }
    }
}
