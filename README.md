[![](https://github.com/wraikny/EffFs/workflows/CI/badge.svg)](https://github.com/wraikny/EffFs/actions?workflow=CI)
[![Nuget](https://img.shields.io/nuget/v/EffFs?style=plastic)](https://www.nuget.org/packages/EffFs/)

# EffFs
F# Effect System based on SRTP.  
Caution: Multiple handlers cannot be composed.  

[SharpLab compilation result](https://sharplab.io/#v2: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) 
of [example.fsx](example/example.fsx)

## Installation
- Available on Nuget: [`dotnet add package EffFs`](https://www.nuget.org/packages/EffFs)


## Example
And [more examples](example/example.fsx)

```fsharp
#load "../src/EffFs/EffFs.fs"
open EffFs

type RandomInt = RandomInt of int with
  static member Effect(_) = Eff.marker<int>

type Logging = Logging of string with
  static member Effect(_) = Eff.marker<unit>

let inline foo() = eff {
  let! a = RandomInt 100
  do! Logging (sprintf "%d" a)
  let b = a + a
  return (a, b)
}

let rand = System.Random()

type Handler = Handler with
  static member inline Value(_, x) = x

  static member inline Handle(RandomInt a, [<InlineIfLambda>] k) =
    rand.Next(a) |> k

  static member inline Handle(Logging s, [<InlineIfLambda>] k) =
    printfn "[Log] %s" s; k()

foo()
|> Eff.handle Handler
|> printfn "%A"


// example output
(*
[Log] 66
(66, 132)
*)
```

## Build
.NET 5.0 or later is required.

```sh
$ dotnet build src/EffFs # Debug
$ dotnet build src/EffFs -c Release
```


## Examples
```
$ dotnet fsi --exec example/example.fs
```

## Make Nuget Package

```
$ # edit RELEASE_NOTES.md
$ dotnet fake build -t assemblyinfo
$ dotnet fake build -t pack
```
