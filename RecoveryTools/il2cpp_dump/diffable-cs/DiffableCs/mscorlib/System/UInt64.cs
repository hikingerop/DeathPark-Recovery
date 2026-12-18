namespace System;

[CLSCompliant(False)]
[IsReadOnly]
[Token(Token = "0x2000122")]
public struct ulong : IComparable, IConvertible, IFormattable, IComparable<UInt64>, IEquatable<UInt64>, ISpanFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003DC")]
	private readonly ulong m_value; //Field offset: 0x0

	[Address(RVA = "0x12B4CBC", Offset = "0x12B4CBC", Length = "0x9C")]
	[Token(Token = "0x6000B0F")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x12B4D58", Offset = "0x12B4D58", Length = "0x14")]
	[Token(Token = "0x6000B10")]
	public override int CompareTo(ulong value) { }

	[Address(RVA = "0x12B4D6C", Offset = "0x12B4D6C", Length = "0x48")]
	[Token(Token = "0x6000B11")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12B4DB4", Offset = "0x12B4DB4", Length = "0x10")]
	[NonVersionable]
	[Token(Token = "0x6000B12")]
	public override bool Equals(ulong obj) { }

	[Address(RVA = "0x12B4DC4", Offset = "0x12B4DC4", Length = "0xC")]
	[Token(Token = "0x6000B13")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12B5478", Offset = "0x12B5478", Length = "0x8")]
	[Token(Token = "0x6000B1D")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x12B5114", Offset = "0x12B5114", Length = "0xC4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000B19")]
	public static ulong Parse(string s, IFormatProvider provider) { }

	[Address(RVA = "0x12B51D8", Offset = "0x12B51D8", Length = "0xD4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000B1A")]
	public static ulong Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[Address(RVA = "0x12B5480", Offset = "0x12B5480", Length = "0x5C")]
	[Token(Token = "0x6000B1E")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x12B5594", Offset = "0x12B5594", Length = "0x5C")]
	[Token(Token = "0x6000B21")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x12B54DC", Offset = "0x12B54DC", Length = "0x5C")]
	[Token(Token = "0x6000B1F")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x12B58D8", Offset = "0x12B58D8", Length = "0x84")]
	[Token(Token = "0x6000B2B")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x12B587C", Offset = "0x12B587C", Length = "0x5C")]
	[Token(Token = "0x6000B2A")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x12B5820", Offset = "0x12B5820", Length = "0x5C")]
	[Token(Token = "0x6000B29")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x12B55F0", Offset = "0x12B55F0", Length = "0x5C")]
	[Token(Token = "0x6000B22")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12B56A8", Offset = "0x12B56A8", Length = "0x5C")]
	[Token(Token = "0x6000B24")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12B5760", Offset = "0x12B5760", Length = "0x5C")]
	[Token(Token = "0x6000B26")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12B5538", Offset = "0x12B5538", Length = "0x5C")]
	[Token(Token = "0x6000B20")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x12B57C4", Offset = "0x12B57C4", Length = "0x5C")]
	[Token(Token = "0x6000B28")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x12B595C", Offset = "0x12B595C", Length = "0xA0")]
	[Token(Token = "0x6000B2C")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x12B564C", Offset = "0x12B564C", Length = "0x5C")]
	[Token(Token = "0x6000B23")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12B5704", Offset = "0x12B5704", Length = "0x5C")]
	[Token(Token = "0x6000B25")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12B57BC", Offset = "0x12B57BC", Length = "0x8")]
	[Token(Token = "0x6000B27")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12B4FB8", Offset = "0x12B4FB8", Length = "0xB8")]
	[Token(Token = "0x6000B17")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x12B4F04", Offset = "0x12B4F04", Length = "0xB4")]
	[Token(Token = "0x6000B16")]
	public string ToString(string format) { }

	[Address(RVA = "0x12B4DD0", Offset = "0x12B4DD0", Length = "0x98")]
	[Token(Token = "0x6000B14")]
	public virtual string ToString() { }

	[Address(RVA = "0x12B4E68", Offset = "0x12B4E68", Length = "0x9C")]
	[Token(Token = "0x6000B15")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x12B5070", Offset = "0x12B5070", Length = "0xA4")]
	[Token(Token = "0x6000B18")]
	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Address(RVA = "0x12B5380", Offset = "0x12B5380", Length = "0xF8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000B1C")]
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out ulong result) { }

	[Address(RVA = "0x12B52AC", Offset = "0x12B52AC", Length = "0xD4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000B1B")]
	public static bool TryParse(string s, out ulong result) { }

}

