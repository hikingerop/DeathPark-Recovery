namespace System.Runtime.Serialization;

[CLSCompliant(False)]
[Token(Token = "0x20003AA")]
public interface IFormatterConverter
{

	[Token(Token = "0x6001CD1")]
	public object Convert(object value, Type type) { }

	[Token(Token = "0x6001CD2")]
	public bool ToBoolean(object value) { }

	[Token(Token = "0x6001CD3")]
	public int ToInt32(object value) { }

	[Token(Token = "0x6001CD4")]
	public long ToInt64(object value) { }

	[Token(Token = "0x6001CD5")]
	public float ToSingle(object value) { }

	[Token(Token = "0x6001CD6")]
	public string ToString(object value) { }

}

