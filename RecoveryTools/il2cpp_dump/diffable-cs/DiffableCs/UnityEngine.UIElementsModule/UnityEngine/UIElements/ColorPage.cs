namespace UnityEngine.UIElements;

[Token(Token = "0x20002A9")]
internal struct ColorPage
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000ABC")]
	public bool isValid; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000ABD")]
	public Color32 pageAndID; //Field offset: 0x4

	[Address(RVA = "0x1CC4338", Offset = "0x1CC4338", Length = "0x9C")]
	[Token(Token = "0x6001288")]
	public static ColorPage Init(RenderChain renderChain, BMPAlloc alloc) { }

	[Address(RVA = "0x1CC43D4", Offset = "0x1CC43D4", Length = "0x10")]
	[Token(Token = "0x6001289")]
	public NativeColorPage ToNativeColorPage() { }

}

