namespace System;

[Token(Token = "0x200009C")]
public sealed class CharEnumerator : IEnumerator, IEnumerator<Char>, IDisposable, ICloneable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000207")]
	private string _str; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000208")]
	private int _index; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000209")]
	private char _currentElement; //Field offset: 0x1C

	[Token(Token = "0x1700005E")]
	public override char Current
	{
		[Address(RVA = "0x122BB4C", Offset = "0x122BB4C", Length = "0x9C")]
		[Token(Token = "0x6000485")]
		 get { } //Length: 156
	}

	[Token(Token = "0x1700005D")]
	private override object System.Collections.IEnumerator.Current
	{
		[Address(RVA = "0x122BB20", Offset = "0x122BB20", Length = "0x2C")]
		[Token(Token = "0x6000484")]
		private get { } //Length: 44
	}

	[Address(RVA = "0x122BA74", Offset = "0x122BA74", Length = "0x30")]
	[Token(Token = "0x6000480")]
	internal CharEnumerator(string str) { }

	[Address(RVA = "0x122BBF8", Offset = "0x122BBF8", Length = "0x38")]
	[Token(Token = "0x6000487")]
	internal CharEnumerator() { }

	[Address(RVA = "0x122BAA4", Offset = "0x122BAA4", Length = "0x8")]
	[Token(Token = "0x6000481")]
	public override object Clone() { }

	[Address(RVA = "0x122BB08", Offset = "0x122BB08", Length = "0x18")]
	[Token(Token = "0x6000483")]
	public override void Dispose() { }

	[Address(RVA = "0x122BB4C", Offset = "0x122BB4C", Length = "0x9C")]
	[Token(Token = "0x6000485")]
	public override char get_Current() { }

	[Address(RVA = "0x122BAAC", Offset = "0x122BAAC", Length = "0x5C")]
	[Token(Token = "0x6000482")]
	public override bool MoveNext() { }

	[Address(RVA = "0x122BBE8", Offset = "0x122BBE8", Length = "0x10")]
	[Token(Token = "0x6000486")]
	public override void Reset() { }

	[Address(RVA = "0x122BB20", Offset = "0x122BB20", Length = "0x2C")]
	[Token(Token = "0x6000484")]
	private override object System.Collections.IEnumerator.get_Current() { }

}

