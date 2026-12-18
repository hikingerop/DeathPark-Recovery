namespace System.Text.RegularExpressions;

[Token(Token = "0x20000B2")]
public class RegexMatchTimeoutException : TimeoutException, ISerializable
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400031E")]
	private readonly string <Input>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400031F")]
	private readonly string <Pattern>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000320")]
	private readonly TimeSpan <MatchTimeout>k__BackingField; //Field offset: 0xA0

	[Token(Token = "0x170000B2")]
	public string Input
	{
		[Address(RVA = "0x16F5318", Offset = "0x16F5318", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003E1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000B4")]
	public TimeSpan MatchTimeout
	{
		[Address(RVA = "0x16F5328", Offset = "0x16F5328", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003E3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000B3")]
	public string Pattern
	{
		[Address(RVA = "0x16F5320", Offset = "0x16F5320", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60003E2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x16F4FAC", Offset = "0x16F4FAC", Length = "0xC0")]
	[Token(Token = "0x60003DD")]
	public RegexMatchTimeoutException(string regexInput, string regexPattern, TimeSpan matchTimeout) { }

	[Address(RVA = "0x16F506C", Offset = "0x16F506C", Length = "0x84")]
	[Token(Token = "0x60003DE")]
	public RegexMatchTimeoutException() { }

	[Address(RVA = "0x16F50F0", Offset = "0x16F50F0", Length = "0x12C")]
	[Token(Token = "0x60003DF")]
	protected RegexMatchTimeoutException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x16F5318", Offset = "0x16F5318", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003E1")]
	public string get_Input() { }

	[Address(RVA = "0x16F5328", Offset = "0x16F5328", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003E3")]
	public TimeSpan get_MatchTimeout() { }

	[Address(RVA = "0x16F5320", Offset = "0x16F5320", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60003E2")]
	public string get_Pattern() { }

	[Address(RVA = "0x16F521C", Offset = "0x16F521C", Length = "0xFC")]
	[Token(Token = "0x60003E0")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}

