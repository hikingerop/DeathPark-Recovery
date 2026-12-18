namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
[Token(Token = "0x2000037")]
public struct Unicode
{
	[GenerateTestsForBurstCompatibility]
	[Token(Token = "0x2000038")]
	internal struct Rune
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000077")]
		public int value; //Field offset: 0x0

		[Address(RVA = "0x17A9E6C", Offset = "0x17A9E6C", Length = "0x78")]
		[ExcludeFromBurstCompatTesting("Takes managed object")]
		[Token(Token = "0x600006F")]
		public virtual bool Equals(object obj) { }

		[Address(RVA = "0x17A9EE4", Offset = "0x17A9EE4", Length = "0x8")]
		[Token(Token = "0x6000070")]
		public virtual int GetHashCode() { }

	}


	[Token(Token = "0x17000011")]
	public static Rune ReplacementCharacter
	{
		[Address(RVA = "0x17A9BE0", Offset = "0x17A9BE0", Length = "0x8")]
		[Token(Token = "0x600006B")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17A9BE0", Offset = "0x17A9BE0", Length = "0x8")]
	[Token(Token = "0x600006B")]
	public static Rune get_ReplacementCharacter() { }

	[Address(RVA = "0x17A9BC4", Offset = "0x17A9BC4", Length = "0xC")]
	[Token(Token = "0x6000069")]
	public static bool IsValidCodePoint(int codepoint) { }

	[Address(RVA = "0x17A9BD0", Offset = "0x17A9BD0", Length = "0x10")]
	[Token(Token = "0x600006A")]
	public static bool NotTrailer(byte b) { }

	[Address(RVA = "0x17A9D6C", Offset = "0x17A9D6C", Length = "0x7C")]
	[Token(Token = "0x600006D")]
	public static ConversionError UcsToUtf16(Char* buffer, ref int index, int capacity, Rune rune) { }

	[Address(RVA = "0x17A9BE8", Offset = "0x17A9BE8", Length = "0x184")]
	[Token(Token = "0x600006C")]
	public static ConversionError Utf8ToUcs(out Rune rune, Byte* buffer, ref int index, int capacity) { }

	[Address(RVA = "0x17A9DE8", Offset = "0x17A9DE8", Length = "0x84")]
	[Token(Token = "0x600006E")]
	public static ConversionError Utf8ToUtf16(Byte* utf8Buffer, int utf8Length, Char* utf16Buffer, out int utf16Length, int utf16Capacity) { }

}

