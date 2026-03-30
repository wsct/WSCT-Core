using System;

namespace WSCT.Core.Events
{
    public class BeforeListReadersEventArgs : EventArgs
    {
        public string Group = null!;
    }
}