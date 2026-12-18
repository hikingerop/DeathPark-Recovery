namespace System.Security.Cryptography.X509Certificates;

[DefaultMember("Item")]
[Token(Token = "0x20000F1")]
public sealed class X509ExtensionCollection : ICollection, IEnumerable
{
	[Token(Token = "0x400047E")]
	private static Byte[] Empty; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400047F")]
	private ArrayList _list; //Field offset: 0x10

	[Token(Token = "0x17000125")]
	public override int Count
	{
		[Address(RVA = "0x1706578", Offset = "0x1706578", Length = "0x20")]
		[Token(Token = "0x60005D6")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000126")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x170FA6C", Offset = "0x170FA6C", Length = "0x20")]
		[Token(Token = "0x60005D7")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000128")]
	public X509Extension Item
	{
		[Address(RVA = "0x1706F08", Offset = "0x1706F08", Length = "0x35C")]
		[Token(Token = "0x60005D9")]
		 get { } //Length: 860
	}

	[Token(Token = "0x17000127")]
	public override object SyncRoot
	{
		[Address(RVA = "0x170FA8C", Offset = "0x170FA8C", Length = "0x4")]
		[Token(Token = "0x60005D8")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x170FC28", Offset = "0x170FC28", Length = "0x68")]
	[Token(Token = "0x60005DE")]
	private static X509ExtensionCollection() { }

	[Address(RVA = "0x1704DE0", Offset = "0x1704DE0", Length = "0x64")]
	[Token(Token = "0x60005D5")]
	public X509ExtensionCollection() { }

	[Address(RVA = "0x1705098", Offset = "0x1705098", Length = "0x70")]
	[Token(Token = "0x60005DA")]
	public int Add(X509Extension extension) { }

	[Address(RVA = "0x1706578", Offset = "0x1706578", Length = "0x20")]
	[Token(Token = "0x60005D6")]
	public override int get_Count() { }

	[Address(RVA = "0x170FA6C", Offset = "0x170FA6C", Length = "0x20")]
	[Token(Token = "0x60005D7")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x1706F08", Offset = "0x1706F08", Length = "0x35C")]
	[Token(Token = "0x60005D9")]
	public X509Extension get_Item(string oid) { }

	[Address(RVA = "0x170FA8C", Offset = "0x170FA8C", Length = "0x4")]
	[Token(Token = "0x60005D8")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x1706598", Offset = "0x1706598", Length = "0x5C")]
	[Token(Token = "0x60005DC")]
	public X509ExtensionEnumerator GetEnumerator() { }

	[Address(RVA = "0x170FA90", Offset = "0x170FA90", Length = "0xF8")]
	[Token(Token = "0x60005DB")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x170FBCC", Offset = "0x170FBCC", Length = "0x5C")]
	[Token(Token = "0x60005DD")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

