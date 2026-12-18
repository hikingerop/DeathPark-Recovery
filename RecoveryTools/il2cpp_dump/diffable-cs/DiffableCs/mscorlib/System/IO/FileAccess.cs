namespace System.IO;

[Flags]
[Token(Token = "0x200060E")]
public enum FileAccess
{
	Read = 1,
	Write = 2,
	ReadWrite = 3,
}

