# Todo, in C#

A Bek OS app written in **C#**: a list of things to do, as a phone's to-do
apps keep one. It is [the Python Todo](https://github.com/bek-family/todo)
written again, the same app in another language: the same page, look and
words, and the same headless tests, whose screens are bit for bit the
Python app's.

- A task is typed into the field at the top and added with Enter.
- A tap on a task ticks it off (its words struck through), and ticks it on
  again.
- The chips show every task, those still to do, or those done; the caption
  says how many are left.
- A task's cross, or a swipe either way, deletes it; Clear done deletes
  every task done. The snackbar's Undo puts back what went, for four
  seconds.

<table>
  <tr>
    <td align="center"><img src="docs/screenshots/added.png" width="200" alt="Three tasks added"><br>Tasks added</td>
    <td align="center"><img src="docs/screenshots/one-done.png" width="200" alt="One task ticked off"><br>One ticked off</td>
    <td align="center"><img src="docs/screenshots/filter-done.png" width="200" alt="The Done filter"><br>The Done filter</td>
  </tr>
  <tr>
    <td align="center"><img src="docs/screenshots/empty.png" width="200" alt="No tasks yet"><br>Nothing yet</td>
    <td align="center"><img src="docs/screenshots/deleted-uz-dark.png" width="200" alt="A task swiped away, Uzbek, dark"><br>Swiped away (Uzbek, dark)</td>
    <td align="center"><img src="docs/screenshots/ru.png" width="200" alt="A task deleted, Russian"><br>Deleted (Russian)</td>
  </tr>
</table>

The screenshots are its headless tests' (`bek-app test`).

The tasks are kept in the app's storage (`needs = ["storage"]`) under one
key, as JSON, in the form the Python app keeps them in. Its words are in
English, Uzbek and Russian (`i18n/`), with each language's plurals; its look
is Bek UI's, in the system's tokens, light and dark.

It is built by the .NET SDK (10) with [componentize-dotnet](https://github.com/bytecodealliance/componentize-dotnet),
which compiles it ahead of time (NativeAOT-LLVM) into a WebAssembly
component of the phone's world: about 4 MB, where the Python app, which
carries CPython, is about 18. `bek-app` writes the world into
`target/bek/cs/wit` at each build, where `todo.csproj` names it. The phone
gives it its page (`dom`), its words (`words`), its own files (`resources`)
and its storage (`host-api`); NativeAOT-LLVM's packages come from the
dotnet-experimental feed (`nuget.config`).

```sh
bek-app build            # target/bek/todo-cs.wasm
bek-app preview          # on this computer, as the phone shows it
bek-app test             # its headless tests (tests/*.toml)
dotnet test tests/unit   # the tasks' own rules
```

| Path | What |
| --- | --- |
| `src/App.cs` | The app: its state, what each event does, the snackbar's time |
| `src/Exports.cs` | The world's exports, `Init` and `Update` |
| `src/Tasks.cs` | The tasks: adding, ticking off, filters, deleting and putting back, and their JSON |
| `src/Page.cs` | The page's parts, and a row for each task shown |
| `src/Words.cs` | Its words in the phone's language, and the markup's put in |
| `src/Store.cs` | The tasks as the storage keeps them |
| `ui/` | Its page (`main.html`) and its look (`style.css`) |
| `docs/screenshots/` | The screenshots above |
| `tests/` | Headless tests (adding; ticking off, filters and Clear done; a swipe in Uzbek, dark; the cross in Russian) and the tasks' unit tests (`tests/unit`, xUnit) |
