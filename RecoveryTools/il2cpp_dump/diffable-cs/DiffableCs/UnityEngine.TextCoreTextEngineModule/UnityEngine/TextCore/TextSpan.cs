namespace UnityEngine.TextCore;

[Token(Token = "0x2000007")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal struct TextSpan
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000018")]
	public int startIndex; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000019")]
	public int length; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400001A")]
	public IntPtr fontAsset; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001B")]
	public int fontSize; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400001C")]
	public Color32 color; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400001D")]
	public FontStyles fontStyle; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400001E")]
	public TextFontWeight fontWeight; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400001F")]
	public int linkID; //Field offset: 0x20

	[Address(RVA = "0x1ACBC90", Offset = "0x1ACBC90", Length = "0x368")]
	[Token(Token = "0x600000C")]
	public virtual string ToString() { }

}

