namespace System.Linq.Expressions;

[Token(Token = "0x20000BF")]
public class SymbolDocumentInfo
{
	[Token(Token = "0x40001CA")]
	internal static readonly Guid DocumentType_Text; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001C9")]
	private readonly string <FileName>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000121")]
	public string FileName
	{
		[Address(RVA = "0x13D9208", Offset = "0x13D9208", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000538")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D9210", Offset = "0x13D9210", Length = "0xA4")]
	[Token(Token = "0x6000539")]
	private static SymbolDocumentInfo() { }

	[Address(RVA = "0x13D9208", Offset = "0x13D9208", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000538")]
	public string get_FileName() { }

}

