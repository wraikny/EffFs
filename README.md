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
