// The tasks' own rules, as the Python app's tests have them.

using Todo;
using Xunit;

public class TasksTests
{
    private static List<string> Words(Tasks tasks) => tasks.All.Select(task => task.Words).ToList();

    [Fact]
    public void ATaskIsAddedAtTheEndItsSpacesTidied()
    {
        var tasks = new Tasks();
        tasks.Add("Buy milk");
        var added = tasks.Add("  Call   mom ");
        Assert.Equal("Call mom", added?.Words);
        Assert.Equal(["Buy milk", "Call mom"], Words(tasks));
        Assert.Null(tasks.Add("   "));
    }

    [Fact]
    public void FiltersShowWhatIsToDoOrDone()
    {
        var tasks = new Tasks();
        var milk = tasks.Add("Buy milk")!;
        var mom = tasks.Add("Call mom")!;
        tasks.Toggle(milk.Number);
        Assert.Equal([mom], tasks.Shown(Filter.Active));
        Assert.Equal([milk], tasks.Shown(Filter.Done));
        Assert.Equal(2, tasks.Shown(Filter.All).Count);
        Assert.Equal((1, 1), (tasks.Left, tasks.DoneCount));
    }

    [Fact]
    public void ATaskTakenAwayGoesBackWhereItWas()
    {
        var tasks = new Tasks();
        foreach (var words in new[] { "a", "b", "c" })
        {
            tasks.Add(words);
        }
        var (place, task) = tasks.Remove(2)!.Value;
        Assert.Equal((1, "b"), (place, task.Words));
        tasks.PutBack(place, task);
        Assert.Equal(["a", "b", "c"], Words(tasks));
    }

    [Fact]
    public void ClearDoneTakesTheDoneOnesAway()
    {
        var tasks = new Tasks();
        foreach (var words in new[] { "a", "b", "c" })
        {
            tasks.Add(words);
        }
        tasks.Toggle(1);
        tasks.Toggle(3);
        var gone = tasks.ClearDone();
        Assert.Equal([0, 2], gone.Select(each => each.Place));
        Assert.Equal(["b"], Words(tasks));
    }

    [Fact]
    public void TheTasksAreKeptAndReadBack()
    {
        var tasks = new Tasks();
        tasks.Add("Нон олиш");
        tasks.Toggle(tasks.Add("Call mom")!.Number);
        var again = Tasks.Decode(tasks.Encode());
        Assert.Equal(Words(tasks), Words(again));
        Assert.Equal([false, true], again.All.Select(task => task.Done));
        Assert.Equal(3, again.Add("next")!.Number);
        Assert.Contains("Нон олиш", tasks.Encode());
    }

    [Fact]
    public void WhatThePythonAppKeptIsReadToo()
    {
        var kept = "{\"next\": 3, \"tasks\": [{\"n\": 1, \"w\": \"Buy milk\", \"d\": true}]}";
        var tasks = Tasks.Decode(kept);
        Assert.Equal(["Buy milk"], Words(tasks));
        Assert.True(tasks.All[0].Done);
        Assert.Equal(3, tasks.NextNumber);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("{\"tasks\": [{\"n\": \"x\"}]}")]
    [InlineData("[1]")]
    public void WhatCannotBeReadIsNoTasks(string? kept)
    {
        Assert.Empty(Tasks.Decode(kept).All);
    }
}
