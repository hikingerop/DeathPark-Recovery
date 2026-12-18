namespace System.Xml;

[Token(Token = "0x20000B1")]
internal sealed class EmptyEnumerator : IEnumerator
{

	[Token(Token = "0x170002B4")]
	private override object System.Collections.IEnumerator.Current
	{
		[Address(RVA = "0x1643660", Offset = "0x1643660", Length = "0x58")]
		[Token(Token = "0x60009CF")]
		private get { } //Length: 88
	}

	[Address(RVA = "0x16436B8", Offset = "0x16436B8", Length = "0x8")]
	[Token(Token = "0x60009D0")]
	public EmptyEnumerator() { }

	[Address(RVA = "0x1643660", Offset = "0x1643660", Length = "0x58")]
	[Token(Token = "0x60009CF")]
	private override object System.Collections.IEnumerator.get_Current() { }

	[Address(RVA = "0x1643654", Offset = "0x1643654", Length = "0x8")]
	[Token(Token = "0x60009CD")]
	private override bool System.Collections.IEnumerator.MoveNext() { }

	[Address(RVA = "0x164365C", Offset = "0x164365C", Length = "0x4")]
	[Token(Token = "0x60009CE")]
	private override void System.Collections.IEnumerator.Reset() { }

}

