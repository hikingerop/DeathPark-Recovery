namespace UnityEngine;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = False, Inherited = False)]
[Token(Token = "0x2000154")]
public sealed class CreateAssetMenuAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400058F")]
	private string <menuName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000590")]
	private string <fileName>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170001A1")]
	public string fileName
	{
		[Address(RVA = "0x1A2C810", Offset = "0x1A2C810", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009B4")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001A0")]
	public string menuName
	{
		[Address(RVA = "0x1A2C808", Offset = "0x1A2C808", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009B3")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A2C818", Offset = "0x1A2C818", Length = "0x8")]
	[Token(Token = "0x60009B5")]
	public CreateAssetMenuAttribute() { }

	[Address(RVA = "0x1A2C810", Offset = "0x1A2C810", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009B4")]
	public void set_fileName(string value) { }

	[Address(RVA = "0x1A2C808", Offset = "0x1A2C808", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009B3")]
	public void set_menuName(string value) { }

}

