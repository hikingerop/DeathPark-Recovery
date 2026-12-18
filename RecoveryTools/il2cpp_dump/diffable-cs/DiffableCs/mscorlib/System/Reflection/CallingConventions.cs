namespace System.Reflection;

[Flags]
[Token(Token = "0x20004AC")]
public enum CallingConventions
{
	Standard = 1,
	VarArgs = 2,
	Any = 3,
	HasThis = 32,
	ExplicitThis = 64,
}

