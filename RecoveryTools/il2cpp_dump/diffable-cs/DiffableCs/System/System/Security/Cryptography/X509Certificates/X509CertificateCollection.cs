namespace System.Security.Cryptography.X509Certificates;

[DefaultMember("Item")]
[Token(Token = "0x20000E4")]
public class X509CertificateCollection : CollectionBase
{
	[Token(Token = "0x20000E5")]
	internal class X509CertificateEnumerator : IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000457")]
		private IEnumerator enumerator; //Field offset: 0x10

		[Token(Token = "0x17000100")]
		public X509Certificate Current
		{
			[Address(RVA = "0x170A3A0", Offset = "0x170A3A0", Length = "0xF0")]
			[Token(Token = "0x6000557")]
			 get { } //Length: 240
		}

		[Token(Token = "0x17000101")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x170A490", Offset = "0x170A490", Length = "0xA4")]
			[Token(Token = "0x6000558")]
			private get { } //Length: 164
		}

		[Address(RVA = "0x170A2D0", Offset = "0x170A2D0", Length = "0xB4")]
		[Token(Token = "0x6000556")]
		public X509CertificateEnumerator(X509CertificateCollection mappings) { }

		[Address(RVA = "0x170A3A0", Offset = "0x170A3A0", Length = "0xF0")]
		[Token(Token = "0x6000557")]
		public X509Certificate get_Current() { }

		[Address(RVA = "0x170A678", Offset = "0x170A678", Length = "0xA0")]
		[Token(Token = "0x600055B")]
		public bool MoveNext() { }

		[Address(RVA = "0x170A490", Offset = "0x170A490", Length = "0xA4")]
		[Token(Token = "0x6000558")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x170A534", Offset = "0x170A534", Length = "0xA0")]
		[Token(Token = "0x6000559")]
		private override bool System.Collections.IEnumerator.MoveNext() { }

		[Address(RVA = "0x170A5D4", Offset = "0x170A5D4", Length = "0xA4")]
		[Token(Token = "0x600055A")]
		private override void System.Collections.IEnumerator.Reset() { }

	}


	[Token(Token = "0x170000FF")]
	public X509Certificate Item
	{
		[Address(RVA = "0x170A1E0", Offset = "0x170A1E0", Length = "0x98")]
		[Token(Token = "0x6000552")]
		 get { } //Length: 152
	}

	[Address(RVA = "0x17068F8", Offset = "0x17068F8", Length = "0x8")]
	[Token(Token = "0x6000550")]
	public X509CertificateCollection() { }

	[Address(RVA = "0x170A0E4", Offset = "0x170A0E4", Length = "0x2C")]
	[Token(Token = "0x6000551")]
	public X509CertificateCollection(X509CertificateCollection value) { }

	[Address(RVA = "0x170A110", Offset = "0x170A110", Length = "0xD0")]
	[Token(Token = "0x6000553")]
	public void AddRange(X509CertificateCollection value) { }

	[Address(RVA = "0x170A1E0", Offset = "0x170A1E0", Length = "0x98")]
	[Token(Token = "0x6000552")]
	public X509Certificate get_Item(int index) { }

	[Address(RVA = "0x170A278", Offset = "0x170A278", Length = "0x58")]
	[Token(Token = "0x6000554")]
	public X509CertificateEnumerator GetEnumerator() { }

	[Address(RVA = "0x170A384", Offset = "0x170A384", Length = "0x1C")]
	[Token(Token = "0x6000555")]
	public virtual int GetHashCode() { }

}

