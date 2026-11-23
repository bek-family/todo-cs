// Todo, a Bek OS app written in C#: tasks added from a field, ticked off,
// filtered (all, to do, done) and deleted (a cross, a swipe, or Clear done),
// Undo putting back what went, for four seconds; kept in the app's storage.
// componentize-dotnet compiles it ahead of time into a component of the
// phone's world; the phone gives it its page (dom), its words (words), its
// own files (resources) and its storage (host-api).

using PhoneAppWorld.wit.Imports.bek.host.v1_2_0;
using PhoneAppWorld.wit.Imports.bek.phone.v0_1_0;
using static Todo.Words;

namespace Todo;

/// <summary>
/// The app's state between updates: its tasks, the filter chosen, and what Undo would put back,
/// until when.
/// </summary>
public sealed class TodoApp
{
    /// <summary>How long the snackbar offers Undo, in milliseconds.</summary>
    private const uint NoticeMs = 4000;

    private readonly uint _root;
    private readonly Page _page;
    private readonly Tasks _tasks;
    private string _locale;
    private Filter _which = Filter.All;
    private List<(int Place, TaskItem Task)> _gone = [];
    private long _noticeUntil;

    public TodoApp()
    {
        _root = IDomImports.Root();
        IDomImports.AddStylesheet(IResourcesImports.Get("ui/style.css") ?? "");
        IDomImports.SetMarkup(_root, IResourcesImports.Get("ui/main.html") ?? "");
        Translate(_root);
        _locale = IHostApiImports.Locale();
        _page = new Page(_root);
        _tasks = Store.Load();
        _page.Show(_tasks, _which);
    }

    /// <summary>
    /// What the person did, done; the snackbar gone once its time is up; the words put in again
    /// when the phone's language changed.
    /// </summary>
    public void Update()
    {
        var events = IDomImports.Events();
        foreach (var happened in events)
        {
            Answer(happened);
        }
        if (_noticeUntil != 0 && IHostApiImports.NowMillis() >= _noticeUntil)
        {
            Forget();
        }
        var languageChanged = IHostApiImports.Locale() != _locale;
        if (languageChanged)
        {
            _locale = IHostApiImports.Locale();
            Translate(_root);
        }
        if (events.Count > 0 || languageChanged)
        {
            _page.Show(_tasks, _which);
        }
    }

    private void Answer(IDomImports.Event happened)
    {
        var at = happened.current;
        if (happened.kind == "submit" && at == _page.Field)
        {
            if (_tasks.Add(happened.value) is not null)
            {
                IDomImports.SetAttribute(_page.Field, "value", "");
                Keep();
            }
        }
        else if (happened.kind == "swipe" && _page.Toggles.TryGetValue(at, out var swiped))
        {
            Delete(swiped);
        }
        else if (happened.kind == "click")
        {
            Click(at);
        }
    }

    private void Click(uint at)
    {
        if (_page.Removes.TryGetValue(at, out var removed))
        {
            Delete(removed);
        }
        else if (_page.Toggles.TryGetValue(at, out var toggled))
        {
            _tasks.Toggle(toggled);
            Keep();
        }
        else if (at == _page.Clear)
        {
            OfferBack(_tasks.ClearDone());
        }
        else if (at == _page.Undo)
        {
            PutBack();
        }
        else if (_page.Filters.FirstOrDefault(each => each.Value == at) is { Value: not 0 } chosen)
        {
            _which = chosen.Key;
        }
    }

    private void Delete(int number)
    {
        if (_tasks.Remove(number) is { } gone)
        {
            OfferBack([gone]);
        }
    }

    /// <summary>
    /// <paramref name="gone"/> taken away, the snackbar saying so and offering Undo.
    /// </summary>
    private void OfferBack(List<(int Place, TaskItem Task)> gone)
    {
        if (gone.Count == 0)
        {
            return;
        }
        Keep();
        _gone = gone;
        _page.Say(gone.Count == 1 ? T("todo-deleted") : T("todo-cleared", gone.Count));
        _noticeUntil = IHostApiImports.NowMillis() + NoticeMs;
        IHostApiImports.RequestFrame(NoticeMs);
    }

    private void PutBack()
    {
        foreach (var (place, task) in _gone.OrderBy(gone => gone.Place))
        {
            _tasks.PutBack(place, task);
        }
        Keep();
        Forget();
    }

    /// <summary>The snackbar gone, and what it offered back.</summary>
    private void Forget()
    {
        (_gone, _noticeUntil) = ([], 0);
        _page.Say(null);
    }

    private void Keep()
    {
        if (!Store.Save(_tasks))
        {
            _page.Say(T("todo-not-kept"));
        }
    }
}
