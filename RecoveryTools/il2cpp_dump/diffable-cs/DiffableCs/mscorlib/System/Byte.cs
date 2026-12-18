namespace System;

[IsReadOnly]
[Token(Token = "0x2000099")]
public struct byte : IComparable, IConvertible, IFormattable, IComparable<Byte>, IEquatable<Byte>, ISpanFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000203")]
	private readonly byte m_value; //Field offset: 0x0

	[Address(RVA = "0x1229108", Offset = "0x1229108", Length = "0x88")]
	[Token(Token = "0x600041F")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x1229190", Offset = "0x1229190", Length = "0xC")]
	[Token(Token = "0x6000420")]
	public override int CompareTo(byte value) { }

	[Address(RVA = "0x122919C", Offset = "0x122919C", Length = "0x48")]
	[Token(Token = "0x6000421")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12291E4", Offset = "0x12291E4", Length = "0x10")]
	[NonVersionable]
	[Token(Token = "0x6000422")]
	public override bool Equals(byte obj) { }

	[Address(RVA = "0x12291F4", Offset = "0x12291F4", Length = "0x8")]
	[Token(Token = "0x6000423")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12299E8", Offset = "0x12299E8", Length = "0x8")]
	[Token(Token = "0x600042F")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x12291FC", Offset = "0x12291FC", Length = "0x8C")]
	[Token(Token = "0x6000424")]
	public static byte Parse(string s, IFormatProvider provider) { }

	[Address(RVA = "0x122941C", Offset = "0x122941C", Length = "0xA4")]
	[Token(Token = "0x6000425")]
	public static byte Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[Address(RVA = "0x1229288", Offset = "0x1229288", Length = "0x194")]
	[Token(Token = "0x6000426")]
	private static byte Parse(ReadOnlySpan<Char> s, NumberStyles style, NumberFormatInfo info) { }

	[Address(RVA = "0x12299F0", Offset = "0x12299F0", Length = "0x5C")]
	[Token(Token = "0x6000430")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x1229B6C", Offset = "0x1229B6C", Length = "0x8")]
	[Token(Token = "0x6000433")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x1229A58", Offset = "0x1229A58", Length = "0x58")]
	[Token(Token = "0x6000431")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x1229F2C", Offset = "0x1229F2C", Length = "0x84")]
	[Token(Token = "0x600043D")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x1229E7C", Offset = "0x1229E7C", Length = "0x58")]
	[Token(Token = "0x600043C")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x1229E18", Offset = "0x1229E18", Length = "0x58")]
	[Token(Token = "0x600043B")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x1229B74", Offset = "0x1229B74", Length = "0x58")]
	[Token(Token = "0x6000434")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x1229C34", Offset = "0x1229C34", Length = "0x58")]
	[Token(Token = "0x6000436")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x1229CF4", Offset = "0x1229CF4", Length = "0x58")]
	[Token(Token = "0x6000438")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x1229AB8", Offset = "0x1229AB8", Length = "0x58")]
	[Token(Token = "0x6000432")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x1229DB4", Offset = "0x1229DB4", Length = "0x58")]
	[Token(Token = "0x600043A")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x1229FB0", Offset = "0x1229FB0", Length = "0x9C")]
	[Token(Token = "0x600043E")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x1229BD4", Offset = "0x1229BD4", Length = "0x58")]
	[Token(Token = "0x6000435")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x1229C94", Offset = "0x1229C94", Length = "0x58")]
	[Token(Token = "0x6000437")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x1229D54", Offset = "0x1229D54", Length = "0x58")]
	[Token(Token = "0x6000439")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12297F0", Offset = "0x12297F0", Length = "0x9C")]
	[Token(Token = "0x600042C")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x122973C", Offset = "0x122973C", Length = "0xB4")]
	[Token(Token = "0x600042B")]
	public string ToString(string format) { }

	[Address(RVA = "0x12296A4", Offset = "0x12296A4", Length = "0x98")]
	[Token(Token = "0x600042A")]
	public virtual string ToString() { }

	[Address(RVA = "0x122988C", Offset = "0x122988C", Length = "0xB8")]
	[Token(Token = "0x600042D")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x1229944", Offset = "0x1229944", Length = "0xA4")]
	[Token(Token = "0x600042E")]
	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Address(RVA = "0x1229540", Offset = "0x1229540", Length = "0xBC")]
	[Token(Token = "0x6000429")]
	private static bool TryParse(ReadOnlySpan<Char> s, NumberStyles style, NumberFormatInfo info, out byte result) { }

	[Address(RVA = "0x12295FC", Offset = "0x12295FC", Length = "0xA8")]
	[Token(Token = "0x6000428")]
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out byte result) { }

	[Address(RVA = "0x12294C0", Offset = "0x12294C0", Length = "0x80")]
	[Token(Token = "0x6000427")]
	public static bool TryParse(string s, out byte result) { }

}

