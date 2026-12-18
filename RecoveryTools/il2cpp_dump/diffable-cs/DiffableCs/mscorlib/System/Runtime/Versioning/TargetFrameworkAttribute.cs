namespace System.Runtime.Versioning;

[AttributeUsage(AttributeTargets::Assembly (1), AllowMultiple = False, Inherited = False)]
[Token(Token = "0x20003A7")]
public sealed class TargetFrameworkAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E7B")]
	private string _frameworkName; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E7C")]
	private string _frameworkDisplayName; //Field offset: 0x18

	[Token(Token = "0x1700039C")]
	public string FrameworkDisplayName
	{
		[Address(RVA = "0x11B7630", Offset = "0x11B7630", Length = "0x8")]
		[Token(Token = "0x6001CCE")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x11B75BC", Offset = "0x11B75BC", Length = "0x74")]
	[Token(Token = "0x6001CCD")]
	public TargetFrameworkAttribute(string frameworkName) { }

	[Address(RVA = "0x11B7630", Offset = "0x11B7630", Length = "0x8")]
	[Token(Token = "0x6001CCE")]
	public void set_FrameworkDisplayName(string value) { }

}

