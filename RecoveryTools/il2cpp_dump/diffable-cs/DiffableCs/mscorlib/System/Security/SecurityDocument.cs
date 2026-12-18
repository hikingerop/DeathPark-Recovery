namespace System.Security;

[Token(Token = "0x20002A3")]
internal sealed class SecurityDocument
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B6A")]
	internal Byte[] m_data; //Field offset: 0x10

	[Address(RVA = "0x11634C4", Offset = "0x11634C4", Length = "0x68")]
	[Token(Token = "0x60016E5")]
	public SecurityDocument(int numData) { }

	[Address(RVA = "0x11635D0", Offset = "0x11635D0", Length = "0x14C")]
	[Token(Token = "0x60016E7")]
	public void AddString(string str, ref int position) { }

	[Address(RVA = "0x1163CC4", Offset = "0x1163CC4", Length = "0x5C")]
	[Token(Token = "0x60016EB")]
	public void AddToken(byte b, ref int position) { }

	[Address(RVA = "0x116371C", Offset = "0x116371C", Length = "0x8C")]
	[Token(Token = "0x60016E8")]
	public void AppendString(string str, ref int position) { }

	[Address(RVA = "0x11637A8", Offset = "0x11637A8", Length = "0x1C")]
	[Token(Token = "0x60016E9")]
	public static int EncodedStringSize(string str) { }

	[Address(RVA = "0x1163D3C", Offset = "0x1163D3C", Length = "0x18")]
	[Token(Token = "0x60016ED")]
	public SecurityElement GetElement(int position, bool bCreate) { }

	[Address(RVA = "0x1163D20", Offset = "0x1163D20", Length = "0x1C")]
	[Token(Token = "0x60016EC")]
	public SecurityElement GetRootElement() { }

	[Address(RVA = "0x11637C4", Offset = "0x11637C4", Length = "0x2E4")]
	[Token(Token = "0x60016EA")]
	public string GetString(ref int position, bool bCreate) { }

	[Address(RVA = "0x116352C", Offset = "0x116352C", Length = "0xA4")]
	[Token(Token = "0x60016E6")]
	public void GuaranteeSize(int size) { }

	[Address(RVA = "0x1163D54", Offset = "0x1163D54", Length = "0x1F0")]
	[Token(Token = "0x60016EE")]
	internal SecurityElement InternalGetElement(ref int position, bool bCreate) { }

}

