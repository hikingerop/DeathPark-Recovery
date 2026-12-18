namespace System;

[CLSCompliant(False)]
[IsReadOnly]
[Token(Token = "0x2000120")]
public struct ushort : IComparable, IConvertible, IFormattable, IComparable<UInt16>, IEquatable<UInt16>, ISpanFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003DA")]
	private readonly ushort m_value; //Field offset: 0x0

	[Address(RVA = "0x12B3148", Offset = "0x12B3148", Length = "0x8C")]
	[Token(Token = "0x6000AD1")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x12B31D4", Offset = "0x12B31D4", Length = "0xC")]
	[Token(Token = "0x6000AD2")]
	public override int CompareTo(ushort value) { }

	[Address(RVA = "0x12B31E0", Offset = "0x12B31E0", Length = "0x48")]
	[Token(Token = "0x6000AD3")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12B3228", Offset = "0x12B3228", Length = "0x10")]
	[NonVersionable]
	[Token(Token = "0x6000AD4")]
	public override bool Equals(ushort obj) { }

	[Address(RVA = "0x12B3238", Offset = "0x12B3238", Length = "0x8")]
	[Token(Token = "0x6000AD5")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12B3948", Offset = "0x12B3948", Length = "0x8")]
	[Token(Token = "0x6000AE0")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x12B34D0", Offset = "0x12B34D0", Length = "0x78")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000ADA")]
	public static ushort Parse(string s, IFormatProvider provider) { }

	[Address(RVA = "0x12B36D4", Offset = "0x12B36D4", Length = "0x90")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000ADB")]
	public static ushort Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[Address(RVA = "0x12B3548", Offset = "0x12B3548", Length = "0x18C")]
	[Token(Token = "0x6000ADC")]
	private static ushort Parse(ReadOnlySpan<Char> s, NumberStyles style, NumberFormatInfo info) { }

	[Address(RVA = "0x12B3950", Offset = "0x12B3950", Length = "0x5C")]
	[Token(Token = "0x6000AE1")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x12B3A64", Offset = "0x12B3A64", Length = "0x5C")]
	[Token(Token = "0x6000AE4")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x12B39AC", Offset = "0x12B39AC", Length = "0x5C")]
	[Token(Token = "0x6000AE2")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x12B3DA8", Offset = "0x12B3DA8", Length = "0x84")]
	[Token(Token = "0x6000AEE")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x12B3D4C", Offset = "0x12B3D4C", Length = "0x5C")]
	[Token(Token = "0x6000AED")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x12B3CF0", Offset = "0x12B3CF0", Length = "0x5C")]
	[Token(Token = "0x6000AEC")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x12B3AC0", Offset = "0x12B3AC0", Length = "0x5C")]
	[Token(Token = "0x6000AE5")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12B3B24", Offset = "0x12B3B24", Length = "0x5C")]
	[Token(Token = "0x6000AE7")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12B3BDC", Offset = "0x12B3BDC", Length = "0x5C")]
	[Token(Token = "0x6000AE9")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12B3A08", Offset = "0x12B3A08", Length = "0x5C")]
	[Token(Token = "0x6000AE3")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x12B3C94", Offset = "0x12B3C94", Length = "0x5C")]
	[Token(Token = "0x6000AEB")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x12B3E2C", Offset = "0x12B3E2C", Length = "0xA0")]
	[Token(Token = "0x6000AEF")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x12B3B1C", Offset = "0x12B3B1C", Length = "0x8")]
	[Token(Token = "0x6000AE6")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12B3B80", Offset = "0x12B3B80", Length = "0x5C")]
	[Token(Token = "0x6000AE8")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12B3C38", Offset = "0x12B3C38", Length = "0x5C")]
	[Token(Token = "0x6000AEA")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12B3374", Offset = "0x12B3374", Length = "0xB8")]
	[Token(Token = "0x6000AD8")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x12B3240", Offset = "0x12B3240", Length = "0x98")]
	[Token(Token = "0x6000AD6")]
	public virtual string ToString() { }

	[Address(RVA = "0x12B32D8", Offset = "0x12B32D8", Length = "0x9C")]
	[Token(Token = "0x6000AD7")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x12B342C", Offset = "0x12B342C", Length = "0xA4")]
	[Token(Token = "0x6000AD9")]
	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Address(RVA = "0x12B37E4", Offset = "0x12B37E4", Length = "0xBC")]
	[Token(Token = "0x6000ADF")]
	private static bool TryParse(ReadOnlySpan<Char> s, NumberStyles style, NumberFormatInfo info, out ushort result) { }

	[Address(RVA = "0x12B38A0", Offset = "0x12B38A0", Length = "0xA8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000ADE")]
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out ushort result) { }

	[Address(RVA = "0x12B3764", Offset = "0x12B3764", Length = "0x80")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000ADD")]
	public static bool TryParse(string s, out ushort result) { }

}

