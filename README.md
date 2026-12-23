# FSharpTechBook2017

[![examples](https://github.com/evilryo0309/FSharpTechBook2017/actions/workflows/examples.yml/badge.svg)](https://github.com/evilryo0309/FSharpTechBook2017/actions/workflows/examples.yml)

Visual F# 2017 的第 2 章範例練習，八個主控台小專案。範例出自一本 2017 年的 F# 書。

*English: Eight small F# console projects, examples from a 2017 F# book (chapter 2). They cover functions, operators, tuples, reference cells, strings, .NET string and date APIs, and recursion. Each one's real output is below.*

**[作品頁 Work page](https://evilryo0309.github.io/work/fsharptechbook2017/)** · [怎麼執行 How to run](#怎麼執行-how-to-run) · [全部的執行結果 Every output](#執行結果)

![其中四個範例印出的結果：函數、遞迴、Tuple、字串與脫逸字元 What four of the examples print](docs/output.png)

## 怎麼執行 How to run

需要 [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)。在方案資料夾執行：

```
dotnet build
dotnet run --project CH02_FSharpSamples08_01
```

每個範例印完結果後會等你按 Enter，再印一行空白行才結束。下面的輸出省略了最後那行空白行。

*English: Install the .NET 10 SDK, then run the two commands above. Each example waits for Enter at the end and prints one blank line, which the blocks below leave out.*

## 範例

| 專案 | 主題 | Topic |
| --- | --- | --- |
| [`CH02_FSharpSamples02_02`](CH02_FSharpSamples02_02/Program.fs) | [函數應用範例](#ch02_fsharpsamples02_02) | Calling a function |
| [`CH02_FSharpSamples05_01`](CH02_FSharpSamples05_01/Program.fs) | [運算子應用程式](#ch02_fsharpsamples05_01) | Operators |
| [`CH02_FSharpSamples05_02`](CH02_FSharpSamples05_02/Program.fs) | [Tuple 運算子與運算式](#ch02_fsharpsamples05_02) | Tuples |
| [`CH02_FSharpSamples05_03`](CH02_FSharpSamples05_03/Program.fs) | [參照運算式（`ref` 儲存格）](#ch02_fsharpsamples05_03) | Reference cells |
| [`CH02_FSharpSamples06_01`](CH02_FSharpSamples06_01/Program.fs) | [字串運算子](#ch02_fsharpsamples06_01) | String operators |
| [`CH02_FSharpSamples06_02`](CH02_FSharpSamples06_02/Program.fs) | [字串變數宣告與脫逸字元](#ch02_fsharpsamples06_02) | Strings and escape characters |
| [`CH02_FSharpSamples07_01`](CH02_FSharpSamples07_01/Program.fs) | [結合 .NET 物件（`String`、`DateTime`）](#ch02_fsharpsamples07_01) | .NET string and date APIs |
| [`CH02_FSharpSamples08_01`](CH02_FSharpSamples08_01/Program.fs) | [遞迴函數，計算費伯納西數列](#ch02_fsharpsamples08_01) | Recursion (Fibonacci) |

## 執行結果

### `CH02_FSharpSamples02_02`

```text
呼叫函數 1, 計算 100 + 300 + 500 + 700 + 900 = 2500
```

### `CH02_FSharpSamples05_01`

```text
6000
57000
23000
True
```

### `CH02_FSharpSamples05_02`

```text
(100, 200)
(1100, 299)
(1099, Visual F# 2017, False)
(1187, Visual F# 2017, True)
```

### `CH02_FSharpSamples05_03`

```text
1200.5
1000.6
2000.85
```

### `CH02_FSharpSamples06_01`

```text
這是一個字串變數
This is A string
ABCDEFGHIJ
Visual F# 2017 String Type
這是一個字串變數    This is A string    ABCDEFGHIJ    Visual F# 2017 String Type
```

### `CH02_FSharpSamples06_02`

```text
1. 這是一個字串變數
This is A string
2. 這是一個字串變數
This is A string\ABCDEFGHIJ
3. 	Visual F# 2017 String Type
```

### `CH02_FSharpSamples07_01`

兩個日期和最後的隨機數字每次執行都不同，這是 2026 年 12 月 23 日那次的結果。

*English: The two dates and the random number on the last line change on every run. This run is from 2026-12-23.*

```text
ABCDEFGHIJKLMNOPQRSTUVWXYZThis is A string
DEFGHIJKLM
100 + 200 + 300 + 400 + 500 = 1500
今天是:2026/12/23
明天是:2026/12/24
330
```

### `CH02_FSharpSamples08_01`

```text
費伯納西數列第 10 項為 55
```

`dotnet fsi check-readme.fsx` 會執行全部範例，並和上面的輸出比對。每次 push 到 `master` 和每個 pull request，GitHub Actions 都會在 Windows 上跑一次。

## 我練了什麼

2020 年 10 月底到 11 月初，一個範例一個 commit，照章節順序把 F# 的基本語法打過一遍：函數宣告、`mutable` 變數、Tuple、參照儲存格、字串處理、呼叫 .NET 類別庫、遞迴。

## 2026 年的更新

- 專案從 .NET Core 3.1 移到 .NET 10（目前的 LTS）。
- `CH02_FSharpSamples06_01` 原本用 `^` 串接字串。.NET 9 SDK 還只是警告（FS0062），.NET 10 SDK 就當成錯誤（FS0101），所以改成 `+`。
- 印中文的五個範例先把主控台輸出設成 UTF-8。沒有這一行，在英文版 Windows 上直接執行編譯好的 `.exe`，中文會變成一串 `?`。
