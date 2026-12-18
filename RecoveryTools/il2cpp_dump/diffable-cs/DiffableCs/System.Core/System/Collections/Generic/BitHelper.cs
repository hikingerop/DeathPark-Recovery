namespace System.Collections.Generic;

[Token(Token = "0x2000285")]
internal sealed class BitHelper
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400048C")]
	private readonly int _length; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400048D")]
	private readonly Int32* _arrayPtr; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400048E")]
	private readonly Int32[] _array; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400048F")]
	private readonly bool _useStackAlloc; //Field offset: 0x28

	[Address(RVA = "0x1421E08", Offset = "0x1421E08", Length = "0x38")]
	[Token(Token = "0x6000CB7")]
	internal BitHelper(Int32* bitArrayPtr, int length) { }

	[Address(RVA = "0x1421E40", Offset = "0x1421E40", Length = "0x30")]
	[Token(Token = "0x6000CB8")]
	internal BitHelper(Int32[] bitArray, int length) { }

	[Address(RVA = "0x1421EEC", Offset = "0x1421EEC", Length = "0x84")]
	[Token(Token = "0x6000CBA")]
	internal bool IsMarked(int bitPosition) { }

	[Address(RVA = "0x1421E70", Offset = "0x1421E70", Length = "0x7C")]
	[Token(Token = "0x6000CB9")]
	internal void MarkBit(int bitPosition) { }

	[Address(RVA = "0x1421F70", Offset = "0x1421F70", Length = "0x14")]
	[Token(Token = "0x6000CBB")]
	internal static int ToIntArrayLength(int n) { }

}

