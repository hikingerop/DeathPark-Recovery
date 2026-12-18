namespace System.Net;

[DefaultMember("Item")]
[Token(Token = "0x2000229")]
internal class PathList
{
	[Token(Token = "0x200022A")]
	private class PathListComparer : IComparer
	{
		[Token(Token = "0x40008BB")]
		internal static readonly PathListComparer StaticInstance; //Field offset: 0x0

		[Address(RVA = "0x17713C4", Offset = "0x17713C4", Length = "0x5C")]
		[Token(Token = "0x6000E49")]
		private static PathListComparer() { }

		[Address(RVA = "0x17713BC", Offset = "0x17713BC", Length = "0x8")]
		[Token(Token = "0x6000E48")]
		public PathListComparer() { }

		[Address(RVA = "0x1771260", Offset = "0x1771260", Length = "0x15C")]
		[Token(Token = "0x6000E47")]
		private override int System.Collections.IComparer.Compare(object ol, object or) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008BA")]
	private SortedList m_list; //Field offset: 0x10

	[Token(Token = "0x17000314")]
	public int Count
	{
		[Address(RVA = "0x176F738", Offset = "0x176F738", Length = "0x20")]
		[Token(Token = "0x6000E40")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000316")]
	public object Item
	{
		[Address(RVA = "0x176E0D8", Offset = "0x176E0D8", Length = "0x20")]
		[Token(Token = "0x6000E43")]
		 get { } //Length: 32
		[Address(RVA = "0x176E0F8", Offset = "0x176E0F8", Length = "0x104")]
		[Token(Token = "0x6000E44")]
		 set { } //Length: 260
	}

	[Token(Token = "0x17000317")]
	public object SyncRoot
	{
		[Address(RVA = "0x176E0B8", Offset = "0x176E0B8", Length = "0x20")]
		[Token(Token = "0x6000E46")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000315")]
	public ICollection Values
	{
		[Address(RVA = "0x176F59C", Offset = "0x176F59C", Length = "0x20")]
		[Token(Token = "0x6000E42")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x176DC00", Offset = "0x176DC00", Length = "0xA4")]
	[Token(Token = "0x6000E3F")]
	public PathList() { }

	[Address(RVA = "0x176F738", Offset = "0x176F738", Length = "0x20")]
	[Token(Token = "0x6000E40")]
	public int get_Count() { }

	[Address(RVA = "0x176E0D8", Offset = "0x176E0D8", Length = "0x20")]
	[Token(Token = "0x6000E43")]
	public object get_Item(string s) { }

	[Address(RVA = "0x176E0B8", Offset = "0x176E0B8", Length = "0x20")]
	[Token(Token = "0x6000E46")]
	public object get_SyncRoot() { }

	[Address(RVA = "0x176F59C", Offset = "0x176F59C", Length = "0x20")]
	[Token(Token = "0x6000E42")]
	public ICollection get_Values() { }

	[Address(RVA = "0x176DCA4", Offset = "0x176DCA4", Length = "0x414")]
	[Token(Token = "0x6000E41")]
	public int GetCookiesCount() { }

	[Address(RVA = "0x1770B34", Offset = "0x1770B34", Length = "0x20")]
	[Token(Token = "0x6000E45")]
	public IEnumerator GetEnumerator() { }

	[Address(RVA = "0x176E0F8", Offset = "0x176E0F8", Length = "0x104")]
	[Token(Token = "0x6000E44")]
	public void set_Item(string s, object value) { }

}

