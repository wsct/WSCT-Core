# Getting Started

## A Basic Example

```csharp
using System.Linq;
using WSCT.Helpers;
using WSCT.ISO7816;
using WSCT.ISO7816.Commands;
using WSCT.Wrapper;
using WSCT.Wrapper.Desktop.Core;

// Connect to PC/SC
var context = new CardContext();
context.Establish();

// Get installed readers
context.ListReaders("");
var allReaders = context.Readers;

// Connect to an ISO7816-4 card in the last reader found
var channel = new CardChannel(context, context.Readers.Last());
channel.Connect(ShareMode.Exclusive, Protocol.Any);

// Build a SELECT command
var capdu = new SelectCommand(
    SelectCommand.SelectionMode.SelectDFName,
    SelectCommand.FileOccurrence.FirstOrOnly,
    SelectCommand.FileControlInformation.ReturnFci,
    "A0 00 00 01 51".FromHexa()
);

// Send it in a CommandResponsePair and get the response back
var crp = new CommandResponsePair(capdu);
crp.Transmit(channel);
var rapdu = crp.RApdu;

// Unpower the card
channel.Disconnect(Disposition.UnpowerCard);

// Disconnect from PC/SC
context.Release();
```

## Prototyping with Fluent Extensions

Extension methods in the [WSCT.Core.Fluent.Helpers](xref:WSCT.Core.Fluent.Helpers) namespace simplify fail-fast prototyping:

```csharp
using System;
using WSCT.Core.Fluent.Helpers;
using WSCT.ISO7816;
using WSCT.Wrapper;
using WSCT.Wrapper.Desktop.Core;

CardContext? cardContext = null;
CardChannel? cardChannel = null;
try
{
    cardContext = new CardContext();

    cardContext
        .Establish()
        .ThrowIfNotSuccess();

    cardContext
        .ListReaderGroups()
        .ThrowIfNotSuccess();

    cardContext
        .ListReaders(cardContext.Groups[0])
        .ThrowIfNotSuccess();

    cardChannel = new CardChannel(cardContext, cardContext.Readers[0]);
    cardChannel
        .Connect(ShareMode.Exclusive, Protocol.Any)
        .ThrowIfNotSuccess();

    new CommandAPDU("00 A4 04 00 07 F0 57 53 43 54 2E 30")
        .Transmit(cardChannel)
        .ThrowIfNotSuccess()
        .ThrowIfSWNot9000()
        .If(r => r.Sw1 == 0x61, (c, r) => Console.WriteLine($"{r.Sw2} bytes are waiting to be retrieved"));

    new CommandAPDU("00 C0 00 00 08")
        .Transmit(cardChannel)
        .ThrowIfNotSuccess()
        .ThrowIfSWNot9000();
}
finally
{
    cardChannel?.Disconnect(Disposition.UnpowerCard);
    cardContext?.Release();
}
```
