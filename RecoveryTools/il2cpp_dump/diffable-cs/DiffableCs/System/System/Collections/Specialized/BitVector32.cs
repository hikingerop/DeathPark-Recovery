namespace System.Collections.Specialized;

[DefaultMember("Item")]
[Token(Token = "0x2000183")]
public struct BitVector32
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005AF")]
	private uint _data; //Field offset: 0x0

	[Token(Token = "0x170001CD")]
	public bool Item
	{
		[Address(RVA = "0x17430B8", Offset = "0x17430B8", Length = "0x10")]
		[Token(Token = "0x6000957")]
		 get { } //Length: 16
		[Address(RVA = "0x17430C8", Offset = "0x17430C8", Length = "0x1C")]
		[Token(Token = "0x6000958")]
		 set { } //Length: 28
	}

	[Address(RVA = "0x17430E4", Offset = "0x17430E4", Length = "0x8")]
	[Token(Token = "0x6000959")]
	public static int CreateMask() { }

	[Address(RVA = "0x17430EC", Offset = "0x17430EC", Length = "0x6C")]
	[Token(Token = "0x600095A")]
	public static int CreateMask(int previous) { }

	[Address(RVA = "0x1743158", Offset = "0x1743158", Length = "0x78")]
	[Token(Token = "0x600095B")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x17430B8", Offset = "0x17430B8", Length = "0x10")]
	[Token(Token = "0x6000957")]
	public bool get_Item(int bit) { }

	[Address(RVA = "0x17431D0", Offset = "0x17431D0", Length = "0x64")]
	[Token(Token = "0x600095C")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17430C8", Offset = "0x17430C8", Length = "0x1C")]
	[Token(Token = "0x6000958")]
	public void set_Item(int bit, bool value) { }

	[Address(RVA = "0x1743234", Offset = "0x1743234", Length = "0xD0")]
	[Token(Token = "0x600095D")]
	public static string ToString(BitVector32 value) { }

	[Address(RVA = "0x1743304", Offset = "0x1743304", Length = "0x8")]
	[Token(Token = "0x600095E")]
	public virtual string ToString() { }

}

