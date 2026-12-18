namespace System;

[CLSCompliant(False)]
[IsReadOnly]
[Token(Token = "0x2000121")]
public struct uint : IComparable, IConvertible, IFormattable, IComparable<UInt32>, IEquatable<UInt32>, ISpanFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40003DB")]
	private readonly uint m_value; //Field offset: 0x0

	[Address(RVA = "0x12B3ECC", Offset = "0x12B3ECC", Length = "0x9C")]
	[Token(Token = "0x6000AF0")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x12B3F68", Offset = "0x12B3F68", Length = "0x14")]
	[Token(Token = "0x6000AF1")]
	public override int CompareTo(uint value) { }

	[Address(RVA = "0x12B3F7C", Offset = "0x12B3F7C", Length = "0x48")]
	[Token(Token = "0x6000AF2")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12B3FC4", Offset = "0x12B3FC4", Length = "0x10")]
	[NonVersionable]
	[Token(Token = "0x6000AF3")]
	public override bool Equals(uint obj) { }

	[Address(RVA = "0x12B3FD4", Offset = "0x12B3FD4", Length = "0x8")]
	[Token(Token = "0x6000AF4")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12B4738", Offset = "0x12B4738", Length = "0x8")]
	[Token(Token = "0x6000AFF")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x12B4320", Offset = "0x12B4320", Length = "0xB4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000AFA")]
	public static uint Parse(string s) { }

	[Address(RVA = "0x12B43D4", Offset = "0x12B43D4", Length = "0xC4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000AFB")]
	public static uint Parse(string s, IFormatProvider provider) { }

	[Address(RVA = "0x12B4498", Offset = "0x12B4498", Length = "0xD4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000AFC")]
	public static uint Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[Address(RVA = "0x12B4740", Offset = "0x12B4740", Length = "0x5C")]
	[Token(Token = "0x6000B00")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x12B4854", Offset = "0x12B4854", Length = "0x5C")]
	[Token(Token = "0x6000B03")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x12B479C", Offset = "0x12B479C", Length = "0x5C")]
	[Token(Token = "0x6000B01")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x12B4B98", Offset = "0x12B4B98", Length = "0x84")]
	[Token(Token = "0x6000B0D")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x12B4B3C", Offset = "0x12B4B3C", Length = "0x5C")]
	[Token(Token = "0x6000B0C")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x12B4AE0", Offset = "0x12B4AE0", Length = "0x5C")]
	[Token(Token = "0x6000B0B")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x12B48B0", Offset = "0x12B48B0", Length = "0x5C")]
	[Token(Token = "0x6000B04")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12B4968", Offset = "0x12B4968", Length = "0x5C")]
	[Token(Token = "0x6000B06")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12B49CC", Offset = "0x12B49CC", Length = "0x5C")]
	[Token(Token = "0x6000B08")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12B47F8", Offset = "0x12B47F8", Length = "0x5C")]
	[Token(Token = "0x6000B02")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x12B4A84", Offset = "0x12B4A84", Length = "0x5C")]
	[Token(Token = "0x6000B0A")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x12B4C1C", Offset = "0x12B4C1C", Length = "0xA0")]
	[Token(Token = "0x6000B0E")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x12B490C", Offset = "0x12B490C", Length = "0x5C")]
	[Token(Token = "0x6000B05")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12B49C4", Offset = "0x12B49C4", Length = "0x8")]
	[Token(Token = "0x6000B07")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12B4A28", Offset = "0x12B4A28", Length = "0x5C")]
	[Token(Token = "0x6000B09")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12B41C4", Offset = "0x12B41C4", Length = "0xB8")]
	[Token(Token = "0x6000AF8")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x12B4110", Offset = "0x12B4110", Length = "0xB4")]
	[Token(Token = "0x6000AF7")]
	public string ToString(string format) { }

	[Address(RVA = "0x12B3FDC", Offset = "0x12B3FDC", Length = "0x98")]
	[Token(Token = "0x6000AF5")]
	public virtual string ToString() { }

	[Address(RVA = "0x12B4074", Offset = "0x12B4074", Length = "0x9C")]
	[Token(Token = "0x6000AF6")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x12B427C", Offset = "0x12B427C", Length = "0xA4")]
	[Token(Token = "0x6000AF9")]
	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Address(RVA = "0x12B4640", Offset = "0x12B4640", Length = "0xF8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000AFE")]
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out uint result) { }

	[Address(RVA = "0x12B456C", Offset = "0x12B456C", Length = "0xD4")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000AFD")]
	public static bool TryParse(string s, out uint result) { }

}

