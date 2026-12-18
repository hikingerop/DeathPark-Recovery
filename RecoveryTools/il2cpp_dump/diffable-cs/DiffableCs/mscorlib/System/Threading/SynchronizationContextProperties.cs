namespace System.Threading;

[Flags]
[Token(Token = "0x20001FD")]
internal enum SynchronizationContextProperties
{
	None = 0,
	RequireWaitNotification = 1,
}

