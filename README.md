# FSharpTechBook2017

Visual F# 2017 的第 2 章範例練習，八個主控台小專案。

*English: Eight small F# console projects from chapter 2 of a Visual F# 2017 study, covering functions, operators, tuples, reference cells, strings, .NET string and date APIs, and recursion.*

## 這是什麼

方案 `FSharpTechBook2017.sln` 收了八個專案，名稱都以 `CH02_FSharpSamples` 開頭。每個專案只有一支 `Program.fs`，執行後把結果印在主控台，再等一次輸入才結束。

| 專案 | 主題（取自程式內的註解） |
| --- | --- |
| `CH02_FSharpSamples02_02` | 函數應用範例 |
| `CH02_FSharpSamples05_01` | 運算子應用程式 |
| `CH02_FSharpSamples05_02` | Tuple 運算子與運算式 |
| `CH02_FSharpSamples05_03` | 參照運算式（`ref` 儲存格） |
| `CH02_FSharpSamples06_01` | 字串運算子 |
| `CH02_FSharpSamples06_02` | 字串變數宣告與脫逸字元 |
| `CH02_FSharpSamples07_01` | 結合 .NET Framework 物件（`String`、`DateTime`） |
| `CH02_FSharpSamples08_01` | 遞迴函數，計算費伯納西數列 |

## 我練了什麼

2020 年 10 月底到 11 月初，一個範例一個 commit，照章節順序把 F# 的基本語法打過一遍：函數宣告、`mutable` 變數、Tuple、參照儲存格、字串處理、呼叫 .NET 類別庫、遞迴。

## 技術

- F#
- .NET Core 3.1 主控台應用程式（各 `.fsproj` 的 `TargetFramework` 是 `netcoreapp3.1`）
- Visual Studio 2019 方案檔

## 怎麼執行

用 Visual Studio 開 `FSharpTechBook2017.sln`，或用 .NET SDK 執行單一專案：

```
dotnet run --project CH02_FSharpSamples08_01
```
