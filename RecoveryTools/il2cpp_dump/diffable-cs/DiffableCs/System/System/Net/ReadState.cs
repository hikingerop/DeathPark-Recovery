namespace System.Net;

[Token(Token = "0x200026A")]
internal enum ReadState
{
	None = 0,
	Status = 1,
	Headers = 2,
	Content = 3,
	Aborted = 4,
}

