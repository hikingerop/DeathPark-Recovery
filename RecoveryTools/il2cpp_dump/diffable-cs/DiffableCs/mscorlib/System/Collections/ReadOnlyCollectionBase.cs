namespace System.Collections;

[Token(Token = "0x200058B")]
public abstract class ReadOnlyCollectionBase : ICollection, IEnumerable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001729")]
	private ArrayList _list; //Field offset: 0x10

	[Token(Token = "0x17000636")]
	public override int Count
	{
		[Address(RVA = "0x124863C", Offset = "0x124863C", Length = "0x24")]
		[Token(Token = "0x60028E6")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000635")]
	protected ArrayList InnerList
	{
		[Address(RVA = "0x12485DC", Offset = "0x12485DC", Length = "0x60")]
		[Token(Token = "0x60028E5")]
		 get { } //Length: 96
	}

	[Token(Token = "0x17000637")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x1248660", Offset = "0x1248660", Length = "0x24")]
		[Token(Token = "0x60028E7")]
		private get { } //Length: 36
	}

	[Token(Token = "0x17000638")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x1248684", Offset = "0x1248684", Length = "0x24")]
		[Token(Token = "0x60028E8")]
		private get { } //Length: 36
	}

	[Address(RVA = "0x1248708", Offset = "0x1248708", Length = "0x8")]
	[Token(Token = "0x60028EB")]
	protected ReadOnlyCollectionBase() { }

	[Address(RVA = "0x124863C", Offset = "0x124863C", Length = "0x24")]
	[Token(Token = "0x60028E6")]
	public override int get_Count() { }

	[Address(RVA = "0x12485DC", Offset = "0x12485DC", Length = "0x60")]
	[Token(Token = "0x60028E5")]
	protected ArrayList get_InnerList() { }

	[Address(RVA = "0x12486E4", Offset = "0x12486E4", Length = "0x24")]
	[Token(Token = "0x60028EA")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x12486A8", Offset = "0x12486A8", Length = "0x3C")]
	[Token(Token = "0x60028E9")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x1248660", Offset = "0x1248660", Length = "0x24")]
	[Token(Token = "0x60028E7")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x1248684", Offset = "0x1248684", Length = "0x24")]
	[Token(Token = "0x60028E8")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

}

