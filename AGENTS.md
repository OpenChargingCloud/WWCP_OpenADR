# Working on WWCP_OpenADR

WWCP_OpenADR implements OpenADR 3.1.0 in C# on .NET 11: how a grid operator tells
charging station operators and local controllers about limits and prices, and
what they report back. It is a library; the grid operator and the local
controller that use it are repositories of their own. Use English for code,
comments, documentation and commit messages, and German with the maintainer.

## Find the right file

| Area | Where |
| --- | --- |
| Programs, events, reports, subscriptions, VENs, resources | `WWCP_OpenADR/DataStructures/` |
| Intervals, payload descriptors, values | `WWCP_OpenADR/DataStructures/Complex/` |
| Strings the specification names: payload, unit and reading types | `WWCP_OpenADR/DataStructures/PredefinedStrings/` |
| The HTTP client and the HTTP API | `WWCP_OpenADR/HTTPClient/`, `WWCP_OpenADR/HTTPServer/` |
| Sign-in and errors: client credentials, problems | `WWCP_OpenADR/Messages/` |
| OpenADR as JSON messages over a WebSocket or SSH | `WWCP_OpenADR/Messaging/` |
| A node for tests, with a web interface | `WWCP_OpenADR_Node/` |
| Tests | `WWCP_OpenADR_Tests/` |

The namespace is `cloud.charging.open.protocols.OpenADRv3`.

## Rules to keep

- **The specification decides**, and where a widespread implementation departs
  from it, reading is lenient and writing is not. The example to follow: the
  `objectType` of an event or report payload descriptor is required, openleadr-rs
  leaves it out, so a missing one is accepted, a wrong one is refused, and it is
  always written. Such an exception gets a comment and a test.
- **One bad event must not be silently half a limit.** What cannot be read is
  refused with a reason that names the property, not skipped.
- `TryParse` returns `false` and an error response. It does not throw for bad
  input.
- **A handler may ask back over the line it was asked on.** This is why
  `OpenADRMessageEndpoint` answers requests apart from the loop that reads them.
  Do not await a handler in that loop.
- Parse and format numbers and times with `CultureInfo.InvariantCulture`.
- Public members are the API of repositories you cannot see from here. Removing or
  renaming one breaks their build.

## Build and test

There is no solution file and no CI here. You need the .NET 11 SDK and, beside
this repository, at the least `Hermod`, `Styx`, `Norn`, `WWCP_Core`, `WWCP_POI`,
`TOTP.NET`, `COSE.NET` and `MetrologicalCBOR.NET`. The projects refer to them by
relative path. The easiest place to work is a superproject that has them in its
`libs/`.

```sh
dotnet test WWCP_OpenADR_Tests/WWCP_OpenADR_Tests.csproj --configuration Release
```

- The tests refer to `HermodTests`: the version of `Microsoft.NET.Test.Sdk` here
  must not be lower than there.
- `AHTTPTests` starts its time server on fixed ports, 7777 and 1234. Two runs on
  one machine at the same time get in each other's way. Give new servers a port
  of the operating system.
- The tests against openleadr-rs are not here but in
  [LocalController](https://github.com/OpenChargingCloud/LocalController):
  `interop/openleadr-rs` and `LocalControllerTests/OpenLEADRTests.cs`. After a
  change of what is on the wire, run them too, or say that you did not.

## Style

Follow the file you are in: block-scoped namespaces, `#region` per member,
framework type names (`String`, `Boolean`, `UInt32`), aligned declarations and
XML documentation on public members. New files start with the AGPL header of the
existing ones. A comment says why, not what.

## Prepare the change

- Add a test that fails without the change. For a data structure, add it to the
  round trips in `OpenADR31RoundTripTests`.
- Commit and push only when the maintainer asks for it. Sign commits, and stage
  files by path, never `git add -A`: several sessions may work in this checkout.
- Push to all three remotes and check each one: `origin` (GitHub), `git1` and
  `git2`.
- State which checks you ran and which you left out.
