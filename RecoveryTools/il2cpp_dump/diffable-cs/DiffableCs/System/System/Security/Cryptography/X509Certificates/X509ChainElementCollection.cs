namespace System.Security.Cryptography.X509Certificates;

[DefaultMember("Item")]
[Token(Token = "0x20000E9")]
public sealed class X509ChainElementCollection : ICollection, IEnumerable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400045E")]
	private ArrayList _list; //Field offset: 0x10

	[Token(Token = "0x1700010A")]
	public override int Count
	{
		[Address(RVA = "0x170B6B0", Offset = "0x170B6B0", Length = "0x20")]
		[Token(Token = "0x600057B")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700010B")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x170B6D0", Offset = "0x170B6D0", Length = "0x20")]
		[Token(Token = "0x600057C")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700010C")]
	public X509ChainElement Item
	{
		[Address(RVA = "0x170B6F0", Offset = "0x170B6F0", Length = "0x98")]
		[Token(Token = "0x600057D")]
		 get { } //Length: 152
	}

	[Token(Token = "0x1700010D")]
	public override object SyncRoot
	{
		[Address(RVA = "0x170B788", Offset = "0x170B788", Length = "0x20")]
		[Token(Token = "0x600057E")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x170B64C", Offset = "0x170B64C", Length = "0x64")]
	[Token(Token = "0x600057A")]
	internal X509ChainElementCollection() { }

	[Address(RVA = "0x170B934", Offset = "0x170B934", Length = "0x9C")]
	[Token(Token = "0x6000582")]
	internal void Add(X509Certificate2 certificate) { }

	[Address(RVA = "0x170B9D0", Offset = "0x170B9D0", Length = "0x20")]
	[Token(Token = "0x6000583")]
	internal void Clear() { }

	[Address(RVA = "0x170B9F0", Offset = "0x170B9F0", Length = "0xF4")]
	[Token(Token = "0x6000584")]
	internal bool Contains(X509Certificate2 certificate) { }

	[Address(RVA = "0x170B6B0", Offset = "0x170B6B0", Length = "0x20")]
	[Token(Token = "0x600057B")]
	public override int get_Count() { }

	[Address(RVA = "0x170B6D0", Offset = "0x170B6D0", Length = "0x20")]
	[Token(Token = "0x600057C")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x170B6F0", Offset = "0x170B6F0", Length = "0x98")]
	[Token(Token = "0x600057D")]
	public X509ChainElement get_Item(int index) { }

	[Address(RVA = "0x170B788", Offset = "0x170B788", Length = "0x20")]
	[Token(Token = "0x600057E")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x170B7C8", Offset = "0x170B7C8", Length = "0x5C")]
	[Token(Token = "0x6000580")]
	public X509ChainElementEnumerator GetEnumerator() { }

	[Address(RVA = "0x170B7A8", Offset = "0x170B7A8", Length = "0x20")]
	[Token(Token = "0x600057F")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x170B8D8", Offset = "0x170B8D8", Length = "0x5C")]
	[Token(Token = "0x6000581")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

