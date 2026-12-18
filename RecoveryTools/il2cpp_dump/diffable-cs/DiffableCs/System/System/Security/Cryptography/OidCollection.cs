namespace System.Security.Cryptography;

[DefaultMember("Item")]
[Token(Token = "0x20000CA")]
public sealed class OidCollection : ICollection, IEnumerable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003AE")]
	private readonly List<Oid> _list; //Field offset: 0x10

	[Token(Token = "0x170000C3")]
	public override int Count
	{
		[Address(RVA = "0x1701120", Offset = "0x1701120", Length = "0x48")]
		[Token(Token = "0x60004BD")]
		 get { } //Length: 72
	}

	[Token(Token = "0x170000C4")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x17013A8", Offset = "0x17013A8", Length = "0x8")]
		[Token(Token = "0x60004C1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000C2")]
	public Oid Item
	{
		[Address(RVA = "0x17010B4", Offset = "0x17010B4", Length = "0x6C")]
		[Token(Token = "0x60004BC")]
		 get { } //Length: 108
	}

	[Token(Token = "0x170000C5")]
	public override object SyncRoot
	{
		[Address(RVA = "0x17013B0", Offset = "0x17013B0", Length = "0x4")]
		[Token(Token = "0x60004C2")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x1700FC4", Offset = "0x1700FC4", Length = "0x80")]
	[Token(Token = "0x60004BA")]
	public OidCollection() { }

	[Address(RVA = "0x1701044", Offset = "0x1701044", Length = "0x70")]
	[Token(Token = "0x60004BB")]
	public int Add(Oid oid) { }

	[Address(RVA = "0x1701120", Offset = "0x1701120", Length = "0x48")]
	[Token(Token = "0x60004BD")]
	public override int get_Count() { }

	[Address(RVA = "0x17013A8", Offset = "0x17013A8", Length = "0x8")]
	[Token(Token = "0x60004C1")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x17010B4", Offset = "0x17010B4", Length = "0x6C")]
	[Token(Token = "0x60004BC")]
	public Oid get_Item(int index) { }

	[Address(RVA = "0x17013B0", Offset = "0x17013B0", Length = "0x4")]
	[Token(Token = "0x60004C2")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x1701168", Offset = "0x1701168", Length = "0x64")]
	[Token(Token = "0x60004BE")]
	public OidEnumerator GetEnumerator() { }

	[Address(RVA = "0x1701200", Offset = "0x1701200", Length = "0x1A8")]
	[Token(Token = "0x60004C0")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x17011FC", Offset = "0x17011FC", Length = "0x4")]
	[Token(Token = "0x60004BF")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

