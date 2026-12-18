namespace UnityEngine.ProBuilder;

[Flags]
[Token(Token = "0x200002F")]
internal enum LogLevel
{
	None = 0,
	Error = 1,
	Warning = 2,
	Info = 4,
	Default = 3,
	All = 255,
}

