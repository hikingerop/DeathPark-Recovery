namespace UnityEngine;

[Token(Token = "0x2000009")]
public sealed class AndroidJavaException : Exception
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000011")]
	private string mJavaStackTrace; //Field offset: 0x90

	[Token(Token = "0x17000002")]
	public virtual string StackTrace
	{
		[Address(RVA = "0x19DC090", Offset = "0x19DC090", Length = "0x24")]
		[Token(Token = "0x60001A3")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x19D8DA4", Offset = "0x19D8DA4", Length = "0x74")]
	[Token(Token = "0x60001A2")]
	internal AndroidJavaException(string message, string javaStackTrace) { }

	[Address(RVA = "0x19DC090", Offset = "0x19DC090", Length = "0x24")]
	[Token(Token = "0x60001A3")]
	public virtual string get_StackTrace() { }

}

