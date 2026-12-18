namespace System.Xml;

[Token(Token = "0x2000091")]
internal sealed class XmlChildEnumerator : IEnumerator
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000425")]
	internal XmlNode container; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000426")]
	internal XmlNode child; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000427")]
	internal bool isFirst; //Field offset: 0x20

	[Token(Token = "0x170001D8")]
	internal XmlNode Current
	{
		[Address(RVA = "0x162F064", Offset = "0x162F064", Length = "0x6C")]
		[Token(Token = "0x600079E")]
		internal get { } //Length: 108
	}

	[Token(Token = "0x170001D7")]
	private override object System.Collections.IEnumerator.Current
	{
		[Address(RVA = "0x162F060", Offset = "0x162F060", Length = "0x4")]
		[Token(Token = "0x600079D")]
		private get { } //Length: 4
	}

	[Address(RVA = "0x162EF74", Offset = "0x162EF74", Length = "0x50")]
	[Token(Token = "0x6000799")]
	internal XmlChildEnumerator(XmlNode container) { }

	[Address(RVA = "0x162F064", Offset = "0x162F064", Length = "0x6C")]
	[Token(Token = "0x600079E")]
	internal XmlNode get_Current() { }

	[Address(RVA = "0x162EFC8", Offset = "0x162EFC8", Length = "0x60")]
	[Token(Token = "0x600079B")]
	internal bool MoveNext() { }

	[Address(RVA = "0x162F060", Offset = "0x162F060", Length = "0x4")]
	[Token(Token = "0x600079D")]
	private override object System.Collections.IEnumerator.get_Current() { }

	[Address(RVA = "0x162EFC4", Offset = "0x162EFC4", Length = "0x4")]
	[Token(Token = "0x600079A")]
	private override bool System.Collections.IEnumerator.MoveNext() { }

	[Address(RVA = "0x162F028", Offset = "0x162F028", Length = "0x38")]
	[Token(Token = "0x600079C")]
	private override void System.Collections.IEnumerator.Reset() { }

}

