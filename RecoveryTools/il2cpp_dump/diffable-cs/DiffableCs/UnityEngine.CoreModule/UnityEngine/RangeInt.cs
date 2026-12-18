namespace UnityEngine;

[Token(Token = "0x2000183")]
public struct RangeInt
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005E7")]
	public int start; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40005E8")]
	public int length; //Field offset: 0x4

	[Token(Token = "0x170001C3")]
	public int end
	{
		[Address(RVA = "0x1A34D60", Offset = "0x1A34D60", Length = "0xC")]
		[Token(Token = "0x6000ABE")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x1A34D6C", Offset = "0x1A34D6C", Length = "0x8")]
	[Token(Token = "0x6000ABF")]
	public RangeInt(int start, int length) { }

	[Address(RVA = "0x1A34D60", Offset = "0x1A34D60", Length = "0xC")]
	[Token(Token = "0x6000ABE")]
	public int get_end() { }

}

