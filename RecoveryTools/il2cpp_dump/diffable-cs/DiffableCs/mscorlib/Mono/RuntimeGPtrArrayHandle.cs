namespace Mono;

[DefaultMember("Item")]
[Token(Token = "0x2000018")]
internal struct RuntimeGPtrArrayHandle
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000090")]
	private GPtrArray* value; //Field offset: 0x0

	[Token(Token = "0x1700000C")]
	internal IntPtr Item
	{
		[Address(RVA = "0x1128048", Offset = "0x1128048", Length = "0x4")]
		[Token(Token = "0x600004D")]
		internal get { } //Length: 4
	}

	[Token(Token = "0x1700000B")]
	internal int Length
	{
		[Address(RVA = "0x1128030", Offset = "0x1128030", Length = "0x18")]
		[Token(Token = "0x600004C")]
		internal get { } //Length: 24
	}

	[Address(RVA = "0x1128010", Offset = "0x1128010", Length = "0x20")]
	[Token(Token = "0x600004B")]
	internal RuntimeGPtrArrayHandle(IntPtr ptr) { }

	[Address(RVA = "0x11280B4", Offset = "0x11280B4", Length = "0x1C")]
	[Token(Token = "0x6000050")]
	internal static void DestroyAndFree(ref RuntimeGPtrArrayHandle h) { }

	[Address(RVA = "0x1128048", Offset = "0x1128048", Length = "0x4")]
	[Token(Token = "0x600004D")]
	internal IntPtr get_Item(int i) { }

	[Address(RVA = "0x1128030", Offset = "0x1128030", Length = "0x18")]
	[Token(Token = "0x600004C")]
	internal int get_Length() { }

	[Address(RVA = "0x11280B0", Offset = "0x11280B0", Length = "0x4")]
	[Token(Token = "0x600004F")]
	private static void GPtrArrayFree(GPtrArray* value) { }

	[Address(RVA = "0x112804C", Offset = "0x112804C", Length = "0x64")]
	[Token(Token = "0x600004E")]
	internal IntPtr Lookup(int i) { }

}

