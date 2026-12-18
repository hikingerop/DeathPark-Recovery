//Type is in global namespace

[Token(Token = "0x2000146")]
public class MessageInfo
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000586")]
	private string <Message>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000587")]
	private float <Duration>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x1700010A")]
	public float Duration
	{
		[Address(RVA = "0xE44300", Offset = "0xE44300", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600061E")]
		 get { } //Length: 8
		[Address(RVA = "0xE44308", Offset = "0xE44308", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600061F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000109")]
	public string Message
	{
		[Address(RVA = "0xE442F0", Offset = "0xE442F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600061C")]
		 get { } //Length: 8
		[Address(RVA = "0xE442F8", Offset = "0xE442F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600061D")]
		 set { } //Length: 8
	}

	[Address(RVA = "0xE44310", Offset = "0xE44310", Length = "0x8")]
	[Token(Token = "0x6000620")]
	public MessageInfo() { }

	[Address(RVA = "0xE44300", Offset = "0xE44300", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600061E")]
	public float get_Duration() { }

	[Address(RVA = "0xE442F0", Offset = "0xE442F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600061C")]
	public string get_Message() { }

	[Address(RVA = "0xE44308", Offset = "0xE44308", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600061F")]
	public void set_Duration(float value) { }

	[Address(RVA = "0xE442F8", Offset = "0xE442F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600061D")]
	public void set_Message(string value) { }

}

