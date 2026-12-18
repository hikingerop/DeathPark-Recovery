namespace System.Text;

[Token(Token = "0x200027F")]
public abstract class EncoderFallbackBuffer
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000AE7")]
	internal Char* charStart; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AE8")]
	internal Char* charEnd; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AE9")]
	internal EncoderNLS encoder; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AEA")]
	internal bool setEncoder; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000AEB")]
	internal bool bUsedEncoder; //Field offset: 0x29
	[FieldOffset(Offset = "0x2A")]
	[Token(Token = "0x4000AEC")]
	internal bool bFallingBack; //Field offset: 0x2A
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000AED")]
	internal int iRecursionCount; //Field offset: 0x2C

	[Token(Token = "0x1700021A")]
	public abstract int Remaining
	{
		[Token(Token = "0x6001526")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1319CE0", Offset = "0x1319CE0", Length = "0x8")]
	[Token(Token = "0x600152D")]
	protected EncoderFallbackBuffer() { }

	[Token(Token = "0x6001522")]
	public abstract bool Fallback(char charUnknown, int index) { }

	[Token(Token = "0x6001523")]
	public abstract bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	[Token(Token = "0x6001526")]
	public abstract int get_Remaining() { }

	[Token(Token = "0x6001524")]
	public abstract char GetNextChar() { }

	[Address(RVA = "0x131A6B4", Offset = "0x131A6B4", Length = "0x190")]
	[Token(Token = "0x600152B")]
	internal override bool InternalFallback(char ch, ref Char* chars) { }

	[Address(RVA = "0x1315B4C", Offset = "0x1315B4C", Length = "0x30")]
	[Token(Token = "0x600152A")]
	internal char InternalGetNextChar() { }

	[Address(RVA = "0x1315B34", Offset = "0x1315B34", Length = "0x18")]
	[Token(Token = "0x6001529")]
	internal void InternalInitialize(Char* charStart, Char* charEnd, EncoderNLS encoder, bool setEncoder) { }

	[Address(RVA = "0x131A69C", Offset = "0x131A69C", Length = "0x18")]
	[Token(Token = "0x6001528")]
	internal void InternalReset() { }

	[Token(Token = "0x6001525")]
	public abstract bool MovePrevious() { }

	[Address(RVA = "0x131A674", Offset = "0x131A674", Length = "0x28")]
	[Token(Token = "0x6001527")]
	public override void Reset() { }

	[Address(RVA = "0x131A844", Offset = "0x131A844", Length = "0x8C")]
	[Token(Token = "0x600152C")]
	internal void ThrowLastCharRecursive(int charRecursive) { }

}

