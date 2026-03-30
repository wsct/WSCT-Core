using WSCT.Core.APDU;

namespace WSCT.Core.Events
{
    public class AfterTransmitEventArgs : AfterEventArgs
    {
        public ICardCommand Command = null!;

        public ICardResponse Response = null!;
    }
}