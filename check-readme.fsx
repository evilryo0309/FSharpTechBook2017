// Runs every example and compares what it prints with its output block in README.md.
// Usage, after `dotnet build`: dotnet fsi check-readme.fsx
open System
open System.Diagnostics
open System.IO
open System.Text
open System.Text.RegularExpressions

let toLines (text: string) =
    text.Replace("\r\n", "\n").Split('\n') |> List.ofArray

/// Maps each `### <project>` heading to the lines of the text block under it.
let outputBlocks (readme: string) =
    let pattern = @"^### `(\w+)`[^\n]*\n(?:(?!^#)[^\n]*\n)*?```text\n(.*?)\n```$"
    Regex.Matches(readme.Replace("\r\n", "\n"), pattern, RegexOptions.Multiline ||| RegexOptions.Singleline)
    |> Seq.map (fun m -> m.Groups[1].Value, toLines m.Groups[2].Value)
    |> Map.ofSeq

/// CH02_FSharpSamples07_01 prints today, tomorrow and a random number, so only their shape is compared.
let maskChangingLines project lines =
    if project <> "CH02_FSharpSamples07_01" then
        lines
    else
        lines
        |> List.map (fun line ->
            let dated = Regex.Replace(line, @"^(今天|明天)是:\d{4}/\d{2}/\d{2}$", "$1是:<date>")
            Regex.Replace(dated, @"^\d{2,3}$", "<random>"))

let run (root: string) project =
    // Not `dotnet run`: the .NET 10 SDK sets the console to UTF-8 for it,
    // and hides an example that prints `?` when it is started directly.
    let program = Path.Combine(root, project, "bin", "Debug", "net10.0", project + ".dll")

    let info =
        ProcessStartInfo(
            "dotnet",
            [ program ],
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            StandardOutputEncoding = UTF8Encoding(false),
            // A shared console would keep the UTF-8 code page that an earlier example set,
            // and hide an example that does not set it.
            CreateNoWindow = true
        )

    use proc = Process.Start info
    proc.StandardInput.Close()
    let output = proc.StandardOutput.ReadToEnd()
    proc.WaitForExit()
    proc.ExitCode, toLines output

/// Every example ends by echoing the line it reads, which is empty here.
let withoutEchoedInput lines =
    match List.rev lines with
    | "" :: "" :: rest -> List.rev rest
    | _ -> lines

let check root blocks project =
    match Map.tryFind project blocks with
    | None -> Error "README.md has no output block for it"
    | Some expected ->
        let exitCode, lines = run root project
        let actual = withoutEchoedInput lines

        if exitCode <> 0 then
            Error $"exit code {exitCode}"
        elif maskChangingLines project actual <> maskChangingLines project expected then
            let show = String.concat "\n    "
            Error $"output differs\n  README:\n    {show expected}\n  actual:\n    {show actual}"
        else
            Ok()

let root = __SOURCE_DIRECTORY__
let blocks = File.ReadAllText(Path.Combine(root, "README.md")) |> outputBlocks

let projects =
    Directory.GetDirectories(root, "CH*") |> Array.map Path.GetFileName |> Array.sort

let results = projects |> Array.map (fun project -> project, check root blocks project)

Console.OutputEncoding <- UTF8Encoding(false)

for project, result in results do
    match result with
    | Ok() -> printfn $"PASS {project}"
    | Error reason -> printfn $"FAIL {project}: {reason}"

let passed = results |> Array.filter (snd >> Result.isOk) |> Array.length
printfn $"{passed} of {projects.Length} examples match README.md"
exit (if projects.Length > 0 && passed = projects.Length then 0 else 1)
