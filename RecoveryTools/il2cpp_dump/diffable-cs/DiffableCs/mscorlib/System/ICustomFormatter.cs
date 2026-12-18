namespace System;

[Token(Token = "0x20000CE")]
public interface ICustomFormatter
{

	[Token(Token = "0x600075D")]
	public string Format(string format, object arg, IFormatProvider formatProvider) { }

}

