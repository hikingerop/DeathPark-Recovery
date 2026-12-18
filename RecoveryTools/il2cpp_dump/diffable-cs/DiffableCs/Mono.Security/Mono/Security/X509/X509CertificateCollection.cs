namespace Mono.Security.X509;

[DefaultMember("Item")]
[Token(Token = "0x2000012")]
public class X509CertificateCollection : CollectionBase, IEnumerable
{
	[Token(Token = "0x2000013")]
	internal class X509CertificateEnumerator : IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000061")]
		private IEnumerator enumerator; //Field offset: 0x10

		[Token(Token = "0x1700003B")]
		public X509Certificate Current
		{
			[Address(RVA = "0x10F9DC0", Offset = "0x10F9DC0", Length = "0xF0")]
			[Token(Token = "0x60000AA")]
			 get { } //Length: 240
		}

		[Token(Token = "0x1700003C")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x110201C", Offset = "0x110201C", Length = "0xA4")]
			[Token(Token = "0x60000AB")]
			private get { } //Length: 164
		}

		[Address(RVA = "0x1101EC4", Offset = "0x1101EC4", Length = "0xB4")]
		[Token(Token = "0x60000A9")]
		public X509CertificateEnumerator(X509CertificateCollection mappings) { }

		[Address(RVA = "0x10F9DC0", Offset = "0x10F9DC0", Length = "0xF0")]
		[Token(Token = "0x60000AA")]
		public X509Certificate get_Current() { }

		[Address(RVA = "0x10FA138", Offset = "0x10FA138", Length = "0xA0")]
		[Token(Token = "0x60000AE")]
		public bool MoveNext() { }

		[Address(RVA = "0x110201C", Offset = "0x110201C", Length = "0xA4")]
		[Token(Token = "0x60000AB")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x11020C0", Offset = "0x11020C0", Length = "0xA0")]
		[Token(Token = "0x60000AC")]
		private override bool System.Collections.IEnumerator.MoveNext() { }

		[Address(RVA = "0x1102160", Offset = "0x1102160", Length = "0xA4")]
		[Token(Token = "0x60000AD")]
		private override void System.Collections.IEnumerator.Reset() { }

	}


	[Token(Token = "0x1700003A")]
	public X509Certificate Item
	{
		[Address(RVA = "0x1101BFC", Offset = "0x1101BFC", Length = "0x98")]
		[Token(Token = "0x60000A0")]
		 get { } //Length: 152
	}

	[Address(RVA = "0x10F6754", Offset = "0x10F6754", Length = "0x8")]
	[Token(Token = "0x600009F")]
	public X509CertificateCollection() { }

	[Address(RVA = "0x10F68E8", Offset = "0x10F68E8", Length = "0x70")]
	[Token(Token = "0x60000A1")]
	public int Add(X509Certificate value) { }

	[Address(RVA = "0x1101C94", Offset = "0x1101C94", Length = "0xD0")]
	[Token(Token = "0x60000A2")]
	public void AddRange(X509CertificateCollection value) { }

	[Address(RVA = "0x1101FB4", Offset = "0x1101FB4", Length = "0x68")]
	[Token(Token = "0x60000A8")]
	private bool Compare(Byte[] array1, Byte[] array2) { }

	[Address(RVA = "0x1101D64", Offset = "0x1101D64", Length = "0x18")]
	[Token(Token = "0x60000A3")]
	public bool Contains(X509Certificate value) { }

	[Address(RVA = "0x1101BFC", Offset = "0x1101BFC", Length = "0x98")]
	[Token(Token = "0x60000A0")]
	public X509Certificate get_Item(int index) { }

	[Address(RVA = "0x10F9D68", Offset = "0x10F9D68", Length = "0x58")]
	[Token(Token = "0x60000A4")]
	public X509CertificateEnumerator GetEnumerator() { }

	[Address(RVA = "0x1101F98", Offset = "0x1101F98", Length = "0x1C")]
	[Token(Token = "0x60000A6")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1101D7C", Offset = "0x1101D7C", Length = "0x148")]
	[Token(Token = "0x60000A7")]
	public int IndexOf(X509Certificate value) { }

	[Address(RVA = "0x1101F78", Offset = "0x1101F78", Length = "0x20")]
	[Token(Token = "0x60000A5")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

