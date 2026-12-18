namespace System;

[Token(Token = "0x20000D3")]
internal interface ISpanFormattable
{

	[Token(Token = "0x6000762")]
	public bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format, IFormatProvider provider) { }

}

