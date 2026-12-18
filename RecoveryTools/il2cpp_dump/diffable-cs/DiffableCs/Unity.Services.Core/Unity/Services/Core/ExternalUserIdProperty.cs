namespace Unity.Services.Core;

[Token(Token = "0x2000002")]
internal class ExternalUserIdProperty
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000001")]
	private Action<String> UserIdChanged; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000002")]
	private string m_UserId; //Field offset: 0x18

	[Token(Token = "0x17000001")]
	public string UserId
	{
		[Address(RVA = "0x19999C4", Offset = "0x19999C4", Length = "0x8")]
		[Token(Token = "0x6000001")]
		 get { } //Length: 8
		[Address(RVA = "0x19999CC", Offset = "0x19999CC", Length = "0x20")]
		[Token(Token = "0x6000002")]
		 set { } //Length: 32
	}

	[Address(RVA = "0x19999EC", Offset = "0x19999EC", Length = "0x8")]
	[Token(Token = "0x6000003")]
	public ExternalUserIdProperty() { }

	[Address(RVA = "0x19999C4", Offset = "0x19999C4", Length = "0x8")]
	[Token(Token = "0x6000001")]
	public string get_UserId() { }

	[Address(RVA = "0x19999CC", Offset = "0x19999CC", Length = "0x20")]
	[Token(Token = "0x6000002")]
	public void set_UserId(string value) { }

}

