// The tasks: each its number, its words and whether it is done, in the
// order they were added; which a filter shows, how many are left, and the
// form the storage keeps them in. Nothing here calls the phone, so that the
// unit tests run it on this computer.

using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Todo;

/// <summary>A filter, as the chips name them: every task, those to do, those done.</summary>
public enum Filter
{
    All,
    Active,
    Done,
}

/// <summary>A task: its number, its words, and whether it is done.</summary>
public sealed class TaskItem(int number, string words, bool done = false)
{
    public int Number { get; } = number;

    public string Words { get; } = words;

    public bool Done { get; set; } = done;
}

/// <summary>The tasks, in the order they were added, and the number the next one takes.</summary>
public sealed class Tasks
{
    /// <summary>The longest a task's words may be: a line, not a document.</summary>
    public const int Longest = 200;

    private readonly List<TaskItem> _tasks;

    public Tasks(IEnumerable<TaskItem>? tasks = null, int nextNumber = 1)
    {
        _tasks = tasks?.ToList() ?? [];
        var afterLast = _tasks.Count == 0 ? 1 : _tasks.Max(task => task.Number) + 1;
        NextNumber = Math.Max(nextNumber, afterLast);
    }

    public IReadOnlyList<TaskItem> All => _tasks;

    public int NextNumber { get; private set; }

    /// <summary>How many are still to do, and how many are done.</summary>
    public int Left => _tasks.Count(task => !task.Done);

    public int DoneCount => _tasks.Count - Left;

    /// <summary>
    /// A task of <paramref name="words"/>, at the end; none for words that are only space.
    /// </summary>
    public TaskItem? Add(string words)
    {
        var parts = words.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var tidy = string.Join(' ', parts);
        if (tidy.Length == 0)
        {
            return null;
        }
        if (tidy.Length > Longest)
        {
            // Not between a surrogate pair's halves.
            var cut = char.IsHighSurrogate(tidy[Longest - 1]) ? Longest - 1 : Longest;
            tidy = tidy[..cut];
        }
        var task = new TaskItem(NextNumber++, tidy);
        _tasks.Add(task);
        return task;
    }

    public TaskItem? Find(int number) => _tasks.Find(task => task.Number == number);

    /// <summary>The task <paramref name="number"/> done, or to do again.</summary>
    public void Toggle(int number)
    {
        if (Find(number) is { } task)
        {
            task.Done = !task.Done;
        }
    }

    /// <summary>
    /// The task <paramref name="number"/> taken away: where it was, and it, to put back.
    /// </summary>
    public (int Place, TaskItem Task)? Remove(int number)
    {
        var place = _tasks.FindIndex(task => task.Number == number);
        if (place < 0)
        {
            return null;
        }
        var task = _tasks[place];
        _tasks.RemoveAt(place);
        return (place, task);
    }

    /// <summary>A task taken away put back where it was.</summary>
    public void PutBack(int place, TaskItem task) =>
        _tasks.Insert(Math.Min(place, _tasks.Count), task);

    /// <summary>The tasks done taken away, each with where it was.</summary>
    public List<(int Place, TaskItem Task)> ClearDone()
    {
        var gone = _tasks.Select((task, place) => (place, task))
            .Where(each => each.task.Done)
            .ToList();
        _tasks.RemoveAll(task => task.Done);
        return gone;
    }

    /// <summary>The tasks the filter <paramref name="which"/> shows.</summary>
    public List<TaskItem> Shown(Filter which) => which switch
    {
        Filter.Active => _tasks.Where(task => !task.Done).ToList(),
        Filter.Done => _tasks.Where(task => task.Done).ToList(),
        _ => [.. _tasks],
    };

    /// <summary>The tasks as the storage keeps them: JSON.</summary>
    public string Encode()
    {
        using var bytes = new MemoryStream();
        var options = new JsonWriterOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };
        using (var json = new Utf8JsonWriter(bytes, options))
        {
            json.WriteStartObject();
            json.WriteNumber("next", NextNumber);
            json.WriteStartArray("tasks");
            foreach (var task in _tasks)
            {
                json.WriteStartObject();
                json.WriteNumber("n", task.Number);
                json.WriteString("w", task.Words);
                json.WriteBoolean("d", task.Done);
                json.WriteEndObject();
            }
            json.WriteEndArray();
            json.WriteEndObject();
        }
        return Encoding.UTF8.GetString(bytes.ToArray());
    }

    /// <summary>
    /// The tasks the storage kept as <paramref name="text"/>; none when it kept nothing, or what it
    /// kept cannot be read.
    /// </summary>
    public static Tasks Decode(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return new Tasks();
        }
        try
        {
            using var kept = JsonDocument.Parse(text);
            var root = kept.RootElement;
            var tasks = root.GetProperty("tasks").EnumerateArray().Select(task => new TaskItem(
                task.GetProperty("n").GetInt32(),
                task.GetProperty("w").GetString() ?? "",
                task.GetProperty("d").GetBoolean())).ToList();
            var next = root.TryGetProperty("next", out var number) ? number.GetInt32() : 1;
            return new Tasks(tasks, next);
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException
            or KeyNotFoundException or FormatException)
        {
            return new Tasks();
        }
    }
}
