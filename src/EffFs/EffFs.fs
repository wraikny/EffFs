namespace EffFs

open System.ComponentModel

[<AbstractClass; Sealed>]
type EffectTypeMarker<'a> = class end

[<Struct>]
type Eff<'a, 'h> = Eff of ('h -> 'a)

[<RequireQualifiedAccess>]
module Eff =

  let inline private apply h (Eff e) = e h

  /// <summary>Mark Effect's type</summary>
  let inline marker<'a> = Unchecked.defaultof<EffectTypeMarker<'a>>

  /// <summary>Access to handler instance</summary>
  let inline capture ([<InlineIfLambda>] f: ^h -> Eff<'a, ^h>) = Eff(fun h -> f h |> apply h)

  // let inline pure'(x: 'a): Eff<'b, ^h> = Eff(fun _ -> (^h: (static member Handle:'a->'b)x))
  let inline pure' (x: 'a) : Eff<'a, ^h> = Eff(fun _ -> x)

  [<NoDynamicInvocation>]
  let inline bind
    ([<InlineIfLambda>] f: 'a -> Eff<'b, ^g>)
    (e: ^ea)
    : Eff<'c, ^h> when ^ea: (static member Effect: ^ea -> EffectTypeMarker<'a>) =
    ((^h or ^g or ^ea): (static member Handle: _ * _ -> _) e, f)

  [<NoDynamicInvocation>]
  let inline flatten (e: ^eea) : Eff<'b, ^h> = bind (fun x -> x) e

  [<NoDynamicInvocation>]
  let inline map ([<InlineIfLambda>] f) e = bind (fun x -> Eff(fun _ -> f x)) e

  [<EditorBrowsable(EditorBrowsableState.Never)>]
  type Recursive<'a, 'b, 'h> = delegate of Recursive<'a, 'b, 'h> -> ('a -> Eff<'b, 'h>)

  /// <summary>Z Combinator to define recursive function</summary>
  let inline fix ([<InlineIfLambda>] f) =
    Recursive(fun g -> f (fun x -> g.Invoke g x))
    |> (fun (r: Recursive<_, _, _>) -> r.Invoke r)

  /// <summary>Handle effect with given handler</summary>
  [<NoDynamicInvocation>]
  let inline handle (handler: ^h) (eff: ^ea) : 'b =
    bind (fun x -> pure' ((^h: (static member Value: _ * _ -> _) handler, x))) eff
    |> apply handler

type Eff<'a, 'h> with

  static member Effect(_: Eff<'t, _>) = Eff.marker<'t>

  static member inline Handle(Eff e: Eff<'b, ^g>, [<InlineIfLambda>] f: 'b -> Eff<'c, ^g>) : Eff<'c, ^g> =
    Eff(fun h -> f (e h) |> (fun (Eff g) -> g h))


[<AutoOpen>]
module Builder =
  type EffBuilder() =
    member inline __.Return(x) = Eff.pure' x

    [<NoDynamicInvocation>]
    member inline __.Bind(e, [<InlineIfLambda>] f) = Eff.bind f e

    [<NoDynamicInvocation>]
    member inline __.ReturnFrom(e) = Eff.bind (fun x -> Eff.pure' x) e

    member inline __.Zero() = Eff.pure' ()

    member inline __.Delay([<InlineIfLambda>] f) = f ()

    [<NoDynamicInvocation>]
    member inline __.Combine(a, b) = Eff.bind (fun () -> b) a

  let eff = EffBuilder()
