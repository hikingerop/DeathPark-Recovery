namespace System.Threading;

[Token(Token = "0x20001C9")]
public enum LazyThreadSafetyMode
{
	None = 0,
	PublicationOnly = 1,
	ExecutionAndPublication = 2,
}

