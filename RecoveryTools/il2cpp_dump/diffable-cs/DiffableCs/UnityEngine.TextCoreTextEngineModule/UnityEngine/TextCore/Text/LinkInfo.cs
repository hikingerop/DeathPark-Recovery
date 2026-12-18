namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000022")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
internal struct LinkInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000AA")]
	public int hashCode; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40000AB")]
	public int linkIdFirstCharacterIndex; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000AC")]
	public int linkIdLength; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40000AD")]
	public int linkTextfirstCharacterIndex; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000AE")]
	public int linkTextLength; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000AF")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule", "UnityEngine.UIElementsModule"})]
	internal Char[] linkId; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000B0")]
	private string m_LinkIdString; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000B1")]
	private string m_LinkTextString; //Field offset: 0x28

	[Address(RVA = "0x1AD13D8", Offset = "0x1AD13D8", Length = "0x44")]
	[Token(Token = "0x600004B")]
	public string GetLinkId() { }

	[Address(RVA = "0x1AD12F4", Offset = "0x1AD12F4", Length = "0xE4")]
	[Token(Token = "0x600004A")]
	public string GetLinkText(TextInfo textInfo) { }

	[Address(RVA = "0x1AD1210", Offset = "0x1AD1210", Length = "0xE4")]
	[Token(Token = "0x6000049")]
	internal void SetLinkId(Char[] text, int startIndex, int length) { }

}

