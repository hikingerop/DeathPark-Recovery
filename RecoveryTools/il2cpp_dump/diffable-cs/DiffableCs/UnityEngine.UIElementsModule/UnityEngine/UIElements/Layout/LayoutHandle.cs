namespace UnityEngine.UIElements.Layout;

[IsReadOnly]
[Token(Token = "0x2000582")]
internal struct LayoutHandle
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40013C2")]
	public readonly int Index; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40013C3")]
	public readonly int Version; //Field offset: 0x4

	[Token(Token = "0x170009D2")]
	public static LayoutHandle Undefined
	{
		[Address(RVA = "0x1BED7C8", Offset = "0x1BED7C8", Length = "0x8")]
		[Token(Token = "0x60026EE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1BED83C", Offset = "0x1BED83C", Length = "0x8")]
	[Token(Token = "0x60026EF")]
	internal LayoutHandle(int index, int version) { }

	[Address(RVA = "0x1BED844", Offset = "0x1BED844", Length = "0x28")]
	[Token(Token = "0x60026F0")]
	public bool Equals(LayoutHandle other) { }

	[Address(RVA = "0x1BED86C", Offset = "0x1BED86C", Length = "0x88")]
	[Token(Token = "0x60026F1")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1BED7C8", Offset = "0x1BED7C8", Length = "0x8")]
	[Token(Token = "0x60026EE")]
	public static LayoutHandle get_Undefined() { }

	[Address(RVA = "0x1BED8F4", Offset = "0x1BED8F4", Length = "0x14")]
	[Token(Token = "0x60026F2")]
	public virtual int GetHashCode() { }

}

