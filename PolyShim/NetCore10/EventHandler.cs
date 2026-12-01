#if (NETFRAMEWORK && !NET45_OR_GREATER)
#nullable enable

namespace System;

// https://learn.microsoft.com/dotnet/api/system.eventhandler-1
internal delegate void EventHandler<TEventArgs>(object sender, TEventArgs e);
#endif
