namespace System.Collections.Specialized;

[DefaultMember("Item")]
[Token(Token = "0x2000188")]
public class StringCollection : IList, ICollection, IEnumerable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005BD")]
	private readonly ArrayList data; //Field offset: 0x10

	[Token(Token = "0x170001E1")]
	public override int Count
	{
		[Address(RVA = "0x1745A0C", Offset = "0x1745A0C", Length = "0x20")]
		[Token(Token = "0x6000998")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170001E4")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x1745AFC", Offset = "0x1745AFC", Length = "0x8")]
		[Token(Token = "0x60009A1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001E0")]
	public string Item
	{
		[Address(RVA = "0x17459A4", Offset = "0x17459A4", Length = "0x48")]
		[Token(Token = "0x6000996")]
		 get { } //Length: 72
		[Address(RVA = "0x17459EC", Offset = "0x17459EC", Length = "0x20")]
		[Token(Token = "0x6000997")]
		 set { } //Length: 32
	}

	[Token(Token = "0x170001E5")]
	public override object SyncRoot
	{
		[Address(RVA = "0x1745B44", Offset = "0x1745B44", Length = "0x20")]
		[Token(Token = "0x60009A4")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170001E3")]
	private override bool System.Collections.IList.IsFixedSize
	{
		[Address(RVA = "0x1745A34", Offset = "0x1745A34", Length = "0x8")]
		[Token(Token = "0x600099A")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170001E2")]
	private override bool System.Collections.IList.IsReadOnly
	{
		[Address(RVA = "0x1745A2C", Offset = "0x1745A2C", Length = "0x8")]
		[Token(Token = "0x6000999")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170001E6")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0x1745B64", Offset = "0x1745B64", Length = "0x4")]
		[Token(Token = "0x60009A5")]
		private get { } //Length: 4
		[Address(RVA = "0x1745B68", Offset = "0x1745B68", Length = "0x4C")]
		[Token(Token = "0x60009A6")]
		private set { } //Length: 76
	}

	[Address(RVA = "0x1745D70", Offset = "0x1745D70", Length = "0x60")]
	[Token(Token = "0x60009AE")]
	public StringCollection() { }

	[Address(RVA = "0x1745A3C", Offset = "0x1745A3C", Length = "0x20")]
	[Token(Token = "0x600099B")]
	public int Add(string value) { }

	[Address(RVA = "0x1745A5C", Offset = "0x1745A5C", Length = "0x20")]
	[Token(Token = "0x600099C")]
	public override void Clear() { }

	[Address(RVA = "0x1745A7C", Offset = "0x1745A7C", Length = "0x20")]
	[Token(Token = "0x600099D")]
	public bool Contains(string value) { }

	[Address(RVA = "0x1745A9C", Offset = "0x1745A9C", Length = "0x20")]
	[Token(Token = "0x600099E")]
	public void CopyTo(String[] array, int index) { }

	[Address(RVA = "0x1745A0C", Offset = "0x1745A0C", Length = "0x20")]
	[Token(Token = "0x6000998")]
	public override int get_Count() { }

	[Address(RVA = "0x1745AFC", Offset = "0x1745AFC", Length = "0x8")]
	[Token(Token = "0x60009A1")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x17459A4", Offset = "0x17459A4", Length = "0x48")]
	[Token(Token = "0x6000996")]
	public string get_Item(int index) { }

	[Address(RVA = "0x1745B44", Offset = "0x1745B44", Length = "0x20")]
	[Token(Token = "0x60009A4")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x1745ABC", Offset = "0x1745ABC", Length = "0x20")]
	[Token(Token = "0x600099F")]
	public int IndexOf(string value) { }

	[Address(RVA = "0x1745ADC", Offset = "0x1745ADC", Length = "0x20")]
	[Token(Token = "0x60009A0")]
	public void Insert(int index, string value) { }

	[Address(RVA = "0x1745B04", Offset = "0x1745B04", Length = "0x20")]
	[Token(Token = "0x60009A2")]
	public void Remove(string value) { }

	[Address(RVA = "0x1745B24", Offset = "0x1745B24", Length = "0x20")]
	[Token(Token = "0x60009A3")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0x17459EC", Offset = "0x17459EC", Length = "0x20")]
	[Token(Token = "0x6000997")]
	public void set_Item(int index, string value) { }

	[Address(RVA = "0x1745D30", Offset = "0x1745D30", Length = "0x20")]
	[Token(Token = "0x60009AC")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x1745D50", Offset = "0x1745D50", Length = "0x20")]
	[Token(Token = "0x60009AD")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x1745BB4", Offset = "0x1745BB4", Length = "0x4C")]
	[Token(Token = "0x60009A7")]
	private override int System.Collections.IList.Add(object value) { }

	[Address(RVA = "0x1745C00", Offset = "0x1745C00", Length = "0x4C")]
	[Token(Token = "0x60009A8")]
	private override bool System.Collections.IList.Contains(object value) { }

	[Address(RVA = "0x1745A34", Offset = "0x1745A34", Length = "0x8")]
	[Token(Token = "0x600099A")]
	private override bool System.Collections.IList.get_IsFixedSize() { }

	[Address(RVA = "0x1745A2C", Offset = "0x1745A2C", Length = "0x8")]
	[Token(Token = "0x6000999")]
	private override bool System.Collections.IList.get_IsReadOnly() { }

	[Address(RVA = "0x1745B64", Offset = "0x1745B64", Length = "0x4")]
	[Token(Token = "0x60009A5")]
	private override object System.Collections.IList.get_Item(int index) { }

	[Address(RVA = "0x1745C4C", Offset = "0x1745C4C", Length = "0x4C")]
	[Token(Token = "0x60009A9")]
	private override int System.Collections.IList.IndexOf(object value) { }

	[Address(RVA = "0x1745C98", Offset = "0x1745C98", Length = "0x4C")]
	[Token(Token = "0x60009AA")]
	private override void System.Collections.IList.Insert(int index, object value) { }

	[Address(RVA = "0x1745CE4", Offset = "0x1745CE4", Length = "0x4C")]
	[Token(Token = "0x60009AB")]
	private override void System.Collections.IList.Remove(object value) { }

	[Address(RVA = "0x1745B68", Offset = "0x1745B68", Length = "0x4C")]
	[Token(Token = "0x60009A6")]
	private override void System.Collections.IList.set_Item(int index, object value) { }

}

