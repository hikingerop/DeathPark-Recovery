namespace System;

[Token(Token = "0x20000A0")]
public sealed class DBNull : ISerializable, IConvertible
{
	[Token(Token = "0x4000216")]
	public static readonly DBNull Value; //Field offset: 0x0

	[Address(RVA = "0x1276204", Offset = "0x1276204", Length = "0x5C")]
	[Token(Token = "0x600058B")]
	private static DBNull() { }

	[Address(RVA = "0x1275CC8", Offset = "0x1275CC8", Length = "0x8")]
	[Token(Token = "0x6000576")]
	private DBNull() { }

	[Address(RVA = "0x1275CD0", Offset = "0x1275CD0", Length = "0x54")]
	[Token(Token = "0x6000577")]
	private DBNull(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1275D24", Offset = "0x1275D24", Length = "0x10")]
	[Token(Token = "0x6000578")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1275D64", Offset = "0x1275D64", Length = "0x8")]
	[Token(Token = "0x600057B")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x1275D6C", Offset = "0x1275D6C", Length = "0x4C")]
	[Token(Token = "0x600057C")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x1275E50", Offset = "0x1275E50", Length = "0x4C")]
	[Token(Token = "0x600057F")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x1275DB8", Offset = "0x1275DB8", Length = "0x4C")]
	[Token(Token = "0x600057D")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x1276148", Offset = "0x1276148", Length = "0x4C")]
	[Token(Token = "0x6000589")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x12760FC", Offset = "0x12760FC", Length = "0x4C")]
	[Token(Token = "0x6000588")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x12760B0", Offset = "0x12760B0", Length = "0x4C")]
	[Token(Token = "0x6000587")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x1275E9C", Offset = "0x1275E9C", Length = "0x4C")]
	[Token(Token = "0x6000580")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x1275F34", Offset = "0x1275F34", Length = "0x4C")]
	[Token(Token = "0x6000582")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x1275FCC", Offset = "0x1275FCC", Length = "0x4C")]
	[Token(Token = "0x6000584")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x1275E04", Offset = "0x1275E04", Length = "0x4C")]
	[Token(Token = "0x600057E")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x1276064", Offset = "0x1276064", Length = "0x4C")]
	[Token(Token = "0x6000586")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x1276194", Offset = "0x1276194", Length = "0x70")]
	[Token(Token = "0x600058A")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x1275EE8", Offset = "0x1275EE8", Length = "0x4C")]
	[Token(Token = "0x6000581")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x1275F80", Offset = "0x1275F80", Length = "0x4C")]
	[Token(Token = "0x6000583")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x1276018", Offset = "0x1276018", Length = "0x4C")]
	[Token(Token = "0x6000585")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x1275D4C", Offset = "0x1275D4C", Length = "0x18")]
	[Token(Token = "0x600057A")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x1275D34", Offset = "0x1275D34", Length = "0x18")]
	[Token(Token = "0x6000579")]
	public virtual string ToString() { }

}

