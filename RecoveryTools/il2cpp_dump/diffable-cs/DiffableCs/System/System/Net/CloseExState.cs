namespace System.Net;

[Flags]
[Token(Token = "0x200020F")]
internal enum CloseExState
{
	Normal = 0,
	Abort = 1,
	Silent = 2,
}

