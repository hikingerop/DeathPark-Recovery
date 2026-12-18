namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(2)]
[Token(Token = "0x20000F2")]
public class JValue : JToken, IEquatable<JValue>, IFormattable, IComparable, IComparable<JValue>, IConvertible
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	[NullableContext(1)]
	[Token(Token = "0x20000F3")]
	private class JValueDynamicProxy : DynamicProxy<JValue>
	{

		[Address(RVA = "0x1387C44", Offset = "0x1387C44", Length = "0x48")]
		[Token(Token = "0x60007DC")]
		public JValueDynamicProxy() { }

		[Address(RVA = "0x1388484", Offset = "0x1388484", Length = "0x314")]
		[Token(Token = "0x60007DB")]
		public virtual bool TryBinaryOperation(JValue instance, BinaryOperationBinder binder, object arg, out object result) { }

		[Address(RVA = "0x13882C4", Offset = "0x13882C4", Length = "0x1C0")]
		[Token(Token = "0x60007DA")]
		public virtual bool TryConvert(JValue instance, ConvertBinder binder, out object result) { }

	}

	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400037E")]
	private JTokenType _valueType; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400037F")]
	private object _value; //Field offset: 0x38

	[Token(Token = "0x1700014E")]
	public virtual bool HasValues
	{
		[Address(RVA = "0x1385794", Offset = "0x1385794", Length = "0x8")]
		[Token(Token = "0x60007B2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700014F")]
	public virtual JTokenType Type
	{
		[Address(RVA = "0x1387010", Offset = "0x1387010", Length = "0x8")]
		[Token(Token = "0x60007BD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000150")]
	public object Value
	{
		[Address(RVA = "0x1387018", Offset = "0x1387018", Length = "0x8")]
		[Token(Token = "0x60007BE")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x137B73C", Offset = "0x137B73C", Length = "0x74")]
	[Token(Token = "0x60007A3")]
	internal JValue(object value, JTokenType type) { }

	[Address(RVA = "0x1376B8C", Offset = "0x1376B8C", Length = "0x30")]
	[Token(Token = "0x60007B1")]
	public JValue(object value) { }

	[Address(RVA = "0x1385180", Offset = "0x1385180", Length = "0x84")]
	[Token(Token = "0x60007AF")]
	public JValue(Uri value) { }

	[Address(RVA = "0x1385090", Offset = "0x1385090", Length = "0x78")]
	[Token(Token = "0x60007AE")]
	public JValue(Guid value) { }

	[Address(RVA = "0x1384440", Offset = "0x1384440", Length = "0x8")]
	[Token(Token = "0x60007AD")]
	public JValue(string value) { }

	[Address(RVA = "0x13848F0", Offset = "0x13848F0", Length = "0x74")]
	[Token(Token = "0x60007AC")]
	public JValue(bool value) { }

	[Address(RVA = "0x1384E34", Offset = "0x1384E34", Length = "0x78")]
	[Token(Token = "0x60007AB")]
	public JValue(DateTimeOffset value) { }

	[Address(RVA = "0x1384FA0", Offset = "0x1384FA0", Length = "0x6C")]
	[Token(Token = "0x60007B0")]
	public JValue(TimeSpan value) { }

	[Address(RVA = "0x138474C", Offset = "0x138474C", Length = "0x40")]
	[Token(Token = "0x60007A9")]
	public JValue(float value) { }

	[Address(RVA = "0x1384804", Offset = "0x1384804", Length = "0x74")]
	[Token(Token = "0x60007A8")]
	public JValue(double value) { }

	[Address(RVA = "0x1384670", Offset = "0x1384670", Length = "0x40")]
	[CLSCompliant(False)]
	[Token(Token = "0x60007A7")]
	public JValue(ulong value) { }

	[Address(RVA = "0x1384C10", Offset = "0x1384C10", Length = "0x7C")]
	[Token(Token = "0x60007A6")]
	public JValue(decimal value) { }

	[Address(RVA = "0x1384560", Offset = "0x1384560", Length = "0x74")]
	[Token(Token = "0x60007A5")]
	public JValue(long value) { }

	[Address(RVA = "0x137B674", Offset = "0x137B674", Length = "0xC0")]
	[NullableContext(1)]
	[Token(Token = "0x60007A4")]
	internal JValue(JValue other, JsonCloneSettings settings) { }

	[Address(RVA = "0x1384D44", Offset = "0x1384D44", Length = "0x6C")]
	[Token(Token = "0x60007AA")]
	public JValue(DateTime value) { }

	[Address(RVA = "0x1386E00", Offset = "0x1386E00", Length = "0x68")]
	[NullableContext(1)]
	[Token(Token = "0x60007B7")]
	internal virtual JToken CloneToken(JsonCloneSettings settings) { }

	[Address(RVA = "0x1385A84", Offset = "0x1385A84", Length = "0xAA0")]
	[Token(Token = "0x60007B4")]
	internal static int Compare(JTokenType valueType, object objA, object objB) { }

	[Address(RVA = "0x138579C", Offset = "0x138579C", Length = "0x2E8")]
	[NullableContext(1)]
	[Token(Token = "0x60007B3")]
	private static int CompareBigInteger(BigInteger i1, object i2) { }

	[Address(RVA = "0x1386524", Offset = "0x1386524", Length = "0xFC")]
	[NullableContext(1)]
	[Token(Token = "0x60007B5")]
	private static int CompareFloat(object objA, object objB) { }

	[Address(RVA = "0x1387D3C", Offset = "0x1387D3C", Length = "0x30")]
	[Token(Token = "0x60007C9")]
	public override int CompareTo(JValue obj) { }

	[Address(RVA = "0x1377040", Offset = "0x1377040", Length = "0x5C")]
	[NullableContext(1)]
	[Token(Token = "0x60007B8")]
	public static JValue CreateComment(string value) { }

	[Address(RVA = "0x1374F24", Offset = "0x1374F24", Length = "0x58")]
	[NullableContext(1)]
	[Token(Token = "0x60007B9")]
	public static JValue CreateNull() { }

	[Address(RVA = "0x137709C", Offset = "0x137709C", Length = "0x58")]
	[NullableContext(1)]
	[Token(Token = "0x60007BA")]
	public static JValue CreateUndefined() { }

	[Address(RVA = "0x138799C", Offset = "0x138799C", Length = "0x10")]
	[Token(Token = "0x60007C1")]
	public override bool Equals(JValue other) { }

	[Address(RVA = "0x13879AC", Offset = "0x13879AC", Length = "0x8C")]
	[Token(Token = "0x60007C2")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1385794", Offset = "0x1385794", Length = "0x8")]
	[Token(Token = "0x60007B2")]
	public virtual bool get_HasValues() { }

	[Address(RVA = "0x1387010", Offset = "0x1387010", Length = "0x8")]
	[Token(Token = "0x60007BD")]
	public virtual JTokenType get_Type() { }

	[Address(RVA = "0x1387018", Offset = "0x1387018", Length = "0x8")]
	[Token(Token = "0x60007BE")]
	public object get_Value() { }

	[Address(RVA = "0x1387A38", Offset = "0x1387A38", Length = "0x18")]
	[Token(Token = "0x60007C3")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1387B94", Offset = "0x1387B94", Length = "0xB0")]
	[NullableContext(1)]
	[Token(Token = "0x60007C7")]
	protected virtual DynamicMetaObject GetMetaObject(Expression parameter) { }

	[Address(RVA = "0x1386E68", Offset = "0x1386E68", Length = "0x1A8")]
	[Token(Token = "0x60007BC")]
	private static JTokenType GetStringValueType(Nullable<JTokenType> current) { }

	[Address(RVA = "0x138546C", Offset = "0x138546C", Length = "0x328")]
	[Token(Token = "0x60007BB")]
	private static JTokenType GetValueType(Nullable<JTokenType> current, object value) { }

	[Address(RVA = "0x1386620", Offset = "0x1386620", Length = "0x7E0")]
	[Token(Token = "0x60007B6")]
	private static bool Operation(ExpressionType operation, object objA, object objB, out object result) { }

	[Address(RVA = "0x1387C8C", Offset = "0x1387C8C", Length = "0xB0")]
	[Token(Token = "0x60007C8")]
	private override int System.IComparable.CompareTo(object obj) { }

	[Address(RVA = "0x1387D6C", Offset = "0x1387D6C", Length = "0xBC")]
	[Token(Token = "0x60007CA")]
	private override TypeCode System.IConvertible.GetTypeCode() { }

	[Address(RVA = "0x1387E28", Offset = "0x1387E28", Length = "0x54")]
	[Token(Token = "0x60007CB")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x1387F24", Offset = "0x1387F24", Length = "0x54")]
	[Token(Token = "0x60007CE")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x1387E7C", Offset = "0x1387E7C", Length = "0x54")]
	[Token(Token = "0x60007CC")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x138826C", Offset = "0x138826C", Length = "0x54")]
	[Token(Token = "0x60007D8")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x1388218", Offset = "0x1388218", Length = "0x54")]
	[Token(Token = "0x60007D7")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x13881C4", Offset = "0x13881C4", Length = "0x54")]
	[Token(Token = "0x60007D6")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x1387F78", Offset = "0x1387F78", Length = "0x54")]
	[Token(Token = "0x60007CF")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x1388020", Offset = "0x1388020", Length = "0x54")]
	[Token(Token = "0x60007D1")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x13880C8", Offset = "0x13880C8", Length = "0x54")]
	[Token(Token = "0x60007D3")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x1387ED0", Offset = "0x1387ED0", Length = "0x54")]
	[Token(Token = "0x60007CD")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x1388170", Offset = "0x1388170", Length = "0x54")]
	[Token(Token = "0x60007D5")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x13882C0", Offset = "0x13882C0", Length = "0x4")]
	[NullableContext(1)]
	[Token(Token = "0x60007D9")]
	private override object System.IConvertible.ToType(Type conversionType, IFormatProvider provider) { }

	[Address(RVA = "0x1387FCC", Offset = "0x1387FCC", Length = "0x54")]
	[Token(Token = "0x60007D0")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x1388074", Offset = "0x1388074", Length = "0x54")]
	[Token(Token = "0x60007D2")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x138811C", Offset = "0x138811C", Length = "0x54")]
	[Token(Token = "0x60007D4")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x1387A88", Offset = "0x1387A88", Length = "0x10C")]
	[Token(Token = "0x60007C6")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

	[Address(RVA = "0x1387A7C", Offset = "0x1387A7C", Length = "0xC")]
	[NullableContext(1)]
	[Token(Token = "0x60007C5")]
	public override string ToString(IFormatProvider formatProvider) { }

	[Address(RVA = "0x1387A50", Offset = "0x1387A50", Length = "0x2C")]
	[NullableContext(1)]
	[Token(Token = "0x60007C4")]
	public virtual string ToString() { }

	[Address(RVA = "0x1387940", Offset = "0x1387940", Length = "0x5C")]
	[NullableContext(1)]
	[Token(Token = "0x60007C0")]
	private static bool ValuesEquals(JValue v1, JValue v2) { }

	[Address(RVA = "0x1387020", Offset = "0x1387020", Length = "0x920")]
	[NullableContext(1)]
	[Token(Token = "0x60007BF")]
	public virtual void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

}

