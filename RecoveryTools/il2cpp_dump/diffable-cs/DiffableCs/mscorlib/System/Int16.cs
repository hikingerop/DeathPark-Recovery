namespace System;

[IsReadOnly]
[Token(Token = "0x20000D6")]
public struct short : IComparable, IConvertible, IFormattable, IComparable<Int16>, IEquatable<Int16>, ISpanFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000350")]
	private readonly short m_value; //Field offset: 0x0

	[Address(RVA = "0x1292CD8", Offset = "0x1292CD8", Length = "0x8C")]
	[Token(Token = "0x6000769")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x1292D64", Offset = "0x1292D64", Length = "0xC")]
	[Token(Token = "0x600076A")]
	public override int CompareTo(short value) { }

	[Address(RVA = "0x1292D70", Offset = "0x1292D70", Length = "0x48")]
	[Token(Token = "0x600076B")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1292DB8", Offset = "0x1292DB8", Length = "0x10")]
	[NonVersionable]
	[Token(Token = "0x600076C")]
	public override bool Equals(short obj) { }

	[Address(RVA = "0x1292DC8", Offset = "0x1292DC8", Length = "0xC")]
	[Token(Token = "0x600076D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1294834", Offset = "0x1294834", Length = "0x8")]
	[Token(Token = "0x6000778")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x1293FE8", Offset = "0x1293FE8", Length = "0x8C")]
	[Token(Token = "0x6000772")]
	public static short Parse(string s, IFormatProvider provider) { }

	[Address(RVA = "0x1294210", Offset = "0x1294210", Length = "0xA4")]
	[Token(Token = "0x6000773")]
	public static short Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[Address(RVA = "0x1294074", Offset = "0x1294074", Length = "0x19C")]
	[Token(Token = "0x6000774")]
	private static short Parse(ReadOnlySpan<Char> s, NumberStyles style, NumberFormatInfo info) { }

	[Address(RVA = "0x129483C", Offset = "0x129483C", Length = "0x5C")]
	[Token(Token = "0x6000779")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x1294950", Offset = "0x1294950", Length = "0x5C")]
	[Token(Token = "0x600077C")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x1294898", Offset = "0x1294898", Length = "0x5C")]
	[Token(Token = "0x600077A")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x1294C94", Offset = "0x1294C94", Length = "0x80")]
	[Token(Token = "0x6000786")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x1294C38", Offset = "0x1294C38", Length = "0x5C")]
	[Token(Token = "0x6000785")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x1294BDC", Offset = "0x1294BDC", Length = "0x5C")]
	[Token(Token = "0x6000784")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x12949AC", Offset = "0x12949AC", Length = "0x8")]
	[Token(Token = "0x600077D")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x1294A10", Offset = "0x1294A10", Length = "0x5C")]
	[Token(Token = "0x600077F")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x1294AC8", Offset = "0x1294AC8", Length = "0x5C")]
	[Token(Token = "0x6000781")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12948F4", Offset = "0x12948F4", Length = "0x5C")]
	[Token(Token = "0x600077B")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x1294B80", Offset = "0x1294B80", Length = "0x5C")]
	[Token(Token = "0x6000783")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x1294D38", Offset = "0x1294D38", Length = "0xA0")]
	[Token(Token = "0x6000787")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x12949B4", Offset = "0x12949B4", Length = "0x5C")]
	[Token(Token = "0x600077E")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x1294A6C", Offset = "0x1294A6C", Length = "0x5C")]
	[Token(Token = "0x6000780")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x1294B24", Offset = "0x1294B24", Length = "0x5C")]
	[Token(Token = "0x6000782")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12932AC", Offset = "0x12932AC", Length = "0x174")]
	[Token(Token = "0x6000770")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x1292DD4", Offset = "0x1292DD4", Length = "0x94")]
	[Token(Token = "0x600076E")]
	public virtual string ToString() { }

	[Address(RVA = "0x1293214", Offset = "0x1293214", Length = "0x98")]
	[Token(Token = "0x600076F")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x1293758", Offset = "0x1293758", Length = "0x114")]
	[Token(Token = "0x6000771")]
	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Address(RVA = "0x1294540", Offset = "0x1294540", Length = "0xC4")]
	[Token(Token = "0x6000777")]
	private static bool TryParse(ReadOnlySpan<Char> s, NumberStyles style, NumberFormatInfo info, out short result) { }

	[Address(RVA = "0x1294604", Offset = "0x1294604", Length = "0xA8")]
	[Token(Token = "0x6000776")]
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out short result) { }

	[Address(RVA = "0x12944C0", Offset = "0x12944C0", Length = "0x80")]
	[Token(Token = "0x6000775")]
	public static bool TryParse(string s, out short result) { }

}

