namespace System.Runtime.Serialization;

[Token(Token = "0x20003B2")]
public class FormatterConverter : IFormatterConverter
{

	[Address(RVA = "0x11B7EA0", Offset = "0x11B7EA0", Length = "0x8")]
	[Token(Token = "0x6001CF4")]
	public FormatterConverter() { }

	[Address(RVA = "0x11B7ABC", Offset = "0x11B7ABC", Length = "0xA0")]
	[Token(Token = "0x6001CED")]
	public override object Convert(object value, Type type) { }

	[Address(RVA = "0x11B7B5C", Offset = "0x11B7B5C", Length = "0x4C")]
	[Token(Token = "0x6001CF3")]
	private static void ThrowValueNullException() { }

	[Address(RVA = "0x11B7BA8", Offset = "0x11B7BA8", Length = "0x98")]
	[Token(Token = "0x6001CEE")]
	public override bool ToBoolean(object value) { }

	[Address(RVA = "0x11B7C40", Offset = "0x11B7C40", Length = "0x98")]
	[Token(Token = "0x6001CEF")]
	public override int ToInt32(object value) { }

	[Address(RVA = "0x11B7CD8", Offset = "0x11B7CD8", Length = "0x98")]
	[Token(Token = "0x6001CF0")]
	public override long ToInt64(object value) { }

	[Address(RVA = "0x11B7D70", Offset = "0x11B7D70", Length = "0x98")]
	[Token(Token = "0x6001CF1")]
	public override float ToSingle(object value) { }

	[Address(RVA = "0x11B7E08", Offset = "0x11B7E08", Length = "0x98")]
	[Token(Token = "0x6001CF2")]
	public override string ToString(object value) { }

}

