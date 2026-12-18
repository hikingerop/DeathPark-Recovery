namespace System.Net;

[Token(Token = "0x2000200")]
internal enum WebExceptionInternalStatus
{
	RequestFatal = 0,
	ServicePointFatal = 1,
	Recoverable = 2,
	Isolated = 3,
}

