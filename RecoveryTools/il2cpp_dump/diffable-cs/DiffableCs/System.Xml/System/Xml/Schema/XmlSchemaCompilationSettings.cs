namespace System.Xml.Schema;

[Token(Token = "0x2000205")]
public sealed class XmlSchemaCompilationSettings
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B17")]
	private bool enableUpaCheck; //Field offset: 0x10

	[Token(Token = "0x1700059C")]
	public bool EnableUpaCheck
	{
		[Address(RVA = "0x15B72F4", Offset = "0x15B72F4", Length = "0x8")]
		[Token(Token = "0x60014BC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15B72D4", Offset = "0x15B72D4", Length = "0x20")]
	[Token(Token = "0x60014BB")]
	public XmlSchemaCompilationSettings() { }

	[Address(RVA = "0x15B72F4", Offset = "0x15B72F4", Length = "0x8")]
	[Token(Token = "0x60014BC")]
	public bool get_EnableUpaCheck() { }

}

