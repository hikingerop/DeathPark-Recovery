namespace UnityEngine.Rendering;

[MovedFrom("UnityEngine.Rendering.RendererUtils")]
[NativeHeader("Runtime/Graphics/ScriptableRenderLoop/RendererList.h")]
[Token(Token = "0x200032B")]
public struct RendererList
{
	[Token(Token = "0x40009B0")]
	public static readonly RendererList nullRendererList; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009AB")]
	internal UIntPtr context; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40009AC")]
	internal uint index; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40009AD")]
	internal uint frame; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40009AE")]
	internal uint type; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40009AF")]
	internal uint contextID; //Field offset: 0x14

	[Token(Token = "0x170002C4")]
	public bool isValid
	{
		[Address(RVA = "0x1A665B0", Offset = "0x1A665B0", Length = "0x3C")]
		[Token(Token = "0x60011E5")]
		 get { } //Length: 60
	}

	[Address(RVA = "0x1A665FC", Offset = "0x1A665FC", Length = "0x54")]
	[Token(Token = "0x60011E7")]
	private static RendererList() { }

	[Address(RVA = "0x1A665EC", Offset = "0x1A665EC", Length = "0x10")]
	[Token(Token = "0x60011E6")]
	internal RendererList(UIntPtr ctx, uint indx) { }

	[Address(RVA = "0x1A665B0", Offset = "0x1A665B0", Length = "0x3C")]
	[Token(Token = "0x60011E5")]
	public bool get_isValid() { }

}

