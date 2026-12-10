# WSCT Core Documentation

## What is WSCT?

WSCT is a framework written in C# initially created to allow any .NET software to connect to [PC/SC][] smart card readers on Windows through the [`winscard.dll`][] library.
WSCT stands for **WinSCard Tools**.

It has evolved into a cross-platform framework allowing any smart card reader to be used across Windows, Linux, and macOS, including virtual smart cards and layered reader/channel stacks.

The project is hosted on [GitHub](https://github.com/wsct/WSCT-Core).

Developed by S. Vernois @ [ENSICAEN][] / [GREYC][] since 2006 with the help of students for proofs of concept.

## The Projects

### WSCT (`WSCT.Core`)

Defines the core abstractions allowing access to smart card readers and smart cards.

#### [WSCT.Core](xref:WSCT.Core) namespace

Main abstractions:
* <xref:WSCT.Core.ICardContext>
* <xref:WSCT.Core.ICardChannel>
* <xref:WSCT.Core.ICardContextObservable> (extends <xref:WSCT.Core.ICardContext> by adding activity observation through events)
* <xref:WSCT.Core.ICardChannelObservable> (extends <xref:WSCT.Core.ICardChannel> by adding activity observation through events)

Decorators allowing observation of an existing context or channel:
* <xref:WSCT.Core.CardContextObservable>
* <xref:WSCT.Core.CardChannelObservable>

Fluent helper extensions in [WSCT.Core.Fluent.Helpers](xref:WSCT.Core.Fluent.Helpers) and LINQ helpers in [WSCT.Linq](xref:WSCT.Linq) simplify prototyping and fail-fast workflows.

#### [WSCT.Stack](xref:WSCT.Stack) namespace

Defines a layered architecture allowing interception and modification of any `ICardContext` or `ICardChannel` operation:
* <xref:WSCT.Stack.ICardContextLayer>
* <xref:WSCT.Stack.ICardChannelLayer>

Layer stack implementations:
* <xref:WSCT.Stack.CardContextStack> (implements <xref:WSCT.Core.ICardContext>)
* <xref:WSCT.Stack.CardChannelStack> (implements <xref:WSCT.Core.ICardChannel>)

#### [WSCT.ISO7816](xref:WSCT.ISO7816) & PC/SC Commands

Defines ISO/IEC 7816-4 command & response APDUs, ATR parsing, status word dictionaries, and PC/SC contactless/storage commands:
* <xref:WSCT.ISO7816.CommandAPDU>
* <xref:WSCT.ISO7816.ResponseAPDU>
* <xref:WSCT.ISO7816.CommandResponsePair>
* [WSCT.ISO7816.Commands](xref:WSCT.ISO7816.Commands), [WSCT.ISO7816.AnswerToReset](xref:WSCT.ISO7816.AnswerToReset), [WSCT.ISO7816.StatusWord](xref:WSCT.ISO7816.StatusWord)
* [WSCT.PCSC.Commands.ContactlessCard](xref:WSCT.PCSC.Commands.ContactlessCard) and [WSCT.PCSC.Commands.StorageCard](xref:WSCT.PCSC.Commands.StorageCard)

### [WSCT.Helpers](xref:WSCT.Helpers)

Defines generic helper utilities shared across WSCT projects (byte/hex/BCD conversions, [BER-TLV](xref:WSCT.Helpers.BasicEncodingRules), [JSON](xref:WSCT.Helpers.Json), [Reflection](xref:WSCT.Helpers.Reflection), and [Security](xref:WSCT.Helpers.Security)).

### [WSCT.Wrapper](xref:WSCT.Wrapper)

#### [WSCT.Wrapper.Desktop](xref:WSCT.Wrapper.Desktop)

Defines an implementation of WSCT abstractions that automatically adapts to desktop operating systems (macOS, Linux, Windows):
* <xref:WSCT.Wrapper.Desktop.Core.CardContextCore> (implements <xref:WSCT.Core.ICardContext>)
* <xref:WSCT.Wrapper.Desktop.Core.CardChannelCore> (implements <xref:WSCT.Core.ICardChannel>)
* <xref:WSCT.Wrapper.Desktop.Core.CardContext> (implements <xref:WSCT.Core.ICardContextObservable>)
* <xref:WSCT.Wrapper.Desktop.Core.CardChannel> (implements <xref:WSCT.Core.ICardChannelObservable>)

Example:

```csharp
using WSCT.Wrapper.Desktop.Core;

var context = new CardContext();
// ...
var cardChannel = new CardChannel(context, "Some reader name");
// ...
```

#### [WSCT.Wrapper.MacOSX](xref:WSCT.Wrapper.MacOSX)

Defines the PC/SC wrapper implementation for macOS.

#### [WSCT.Wrapper.PCSCLite32](xref:WSCT.Wrapper.PCSCLite32)

Defines the PC/SC wrapper implementation (`pcsclite`) for 32-bit Linux operating systems.

#### [WSCT.Wrapper.PCSCLite64](xref:WSCT.Wrapper.PCSCLite64)

Defines the PC/SC wrapper implementation (`pcsclite`) for 64-bit Linux operating systems.

#### [WSCT.Wrapper.WinSCard](xref:WSCT.Wrapper.WinSCard)

Defines the PC/SC wrapper implementation (`winscard.dll`) for Windows operating systems.

[PC/SC]: https://pcscworkgroup.com/
[`winscard.dll`]: https://learn.microsoft.com/en-us/windows/win32/api/winscard/
[ENSICAEN]: https://www.ensicaen.fr/
[GREYC]: https://www.greyc.fr/en/equipes/safe-2/
