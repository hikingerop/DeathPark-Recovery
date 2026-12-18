namespace UnityEngine.Android;

[Token(Token = "0x200001F")]
public class AndroidLocale
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400005E")]
	private readonly string <country>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400005F")]
	private readonly string <language>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000004")]
	public string country
	{
		[Address(RVA = "0x19E2A40", Offset = "0x19E2A40", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000233")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000005")]
	public string language
	{
		[Address(RVA = "0x19E2A48", Offset = "0x19E2A48", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000234")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x19E2A50", Offset = "0x19E2A50", Length = "0x2C")]
	[Token(Token = "0x6000235")]
	internal AndroidLocale(string _country, string _language) { }

	[Address(RVA = "0x19E2A40", Offset = "0x19E2A40", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000233")]
	public string get_country() { }

	[Address(RVA = "0x19E2A48", Offset = "0x19E2A48", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000234")]
	public string get_language() { }

}

