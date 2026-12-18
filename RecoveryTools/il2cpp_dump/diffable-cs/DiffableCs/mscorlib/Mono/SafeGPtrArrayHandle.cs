namespace Mono;

[DefaultMember("Item")]
[Token(Token = "0x2000027")]
internal struct SafeGPtrArrayHandle : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000BA")]
	private RuntimeGPtrArrayHandle handle; //Field offset: 0x0

	[Token(Token = "0x1700000E")]
	internal IntPtr Item
	{
		[Address(RVA = "0x1128328", Offset = "0x1128328", Length = "0x4")]
		[Token(Token = "0x600005A")]
		internal get { } //Length: 4
	}

	[Token(Token = "0x1700000D")]
	internal int Length
	{
		[Address(RVA = "0x1128310", Offset = "0x1128310", Length = "0x18")]
		[Token(Token = "0x6000059")]
		internal get { } //Length: 24
	}

	[Address(RVA = "0x11282D4", Offset = "0x11282D4", Length = "0x20")]
	[Token(Token = "0x6000057")]
	internal SafeGPtrArrayHandle(IntPtr ptr) { }

	[Address(RVA = "0x11282F4", Offset = "0x11282F4", Length = "0x1C")]
	[Token(Token = "0x6000058")]
	public override void Dispose() { }

	[Address(RVA = "0x1128328", Offset = "0x1128328", Length = "0x4")]
	[Token(Token = "0x600005A")]
	internal IntPtr get_Item(int i) { }

	[Address(RVA = "0x1128310", Offset = "0x1128310", Length = "0x18")]
	[Token(Token = "0x6000059")]
	internal int get_Length() { }

}

