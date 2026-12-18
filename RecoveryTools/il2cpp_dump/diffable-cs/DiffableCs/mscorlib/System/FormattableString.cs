namespace System;

[Token(Token = "0x20000B0")]
public abstract class FormattableString : IFormattable
{

	[Token(Token = "0x1700007F")]
	public abstract int ArgumentCount
	{
		[Token(Token = "0x6000662")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700007E")]
	public abstract string Format
	{
		[Token(Token = "0x6000660")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x127FEC8", Offset = "0x127FEC8", Length = "0x8")]
	[Token(Token = "0x6000667")]
	protected FormattableString() { }

	[Token(Token = "0x6000662")]
	public abstract int get_ArgumentCount() { }

	[Token(Token = "0x6000660")]
	public abstract string get_Format() { }

	[Token(Token = "0x6000663")]
	public abstract object GetArgument(int index) { }

	[Token(Token = "0x6000661")]
	public abstract Object[] GetArguments() { }

	[Address(RVA = "0x127FE50", Offset = "0x127FE50", Length = "0x10")]
	[Token(Token = "0x6000665")]
	private override string System.IFormattable.ToString(string ignored, IFormatProvider formatProvider) { }

	[Token(Token = "0x6000664")]
	public abstract string ToString(IFormatProvider formatProvider) { }

	[Address(RVA = "0x127FE60", Offset = "0x127FE60", Length = "0x68")]
	[Token(Token = "0x6000666")]
	public virtual string ToString() { }

}

