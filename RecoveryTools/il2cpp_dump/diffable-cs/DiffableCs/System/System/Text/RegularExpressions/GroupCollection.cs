namespace System.Text.RegularExpressions;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(System.Text.RegularExpressions.CollectionDebuggerProxy`1<System.Text.RegularExpressions.Group>))]
[DefaultMember("Item")]
[Token(Token = "0x200009E")]
public class GroupCollection : IList<Group>, ICollection<Group>, IEnumerable<Group>, IEnumerable, IReadOnlyList<Group>, IReadOnlyCollection<Group>, IList, ICollection
{
	[Token(Token = "0x200009F")]
	private sealed class Enumerator : IEnumerator<Group>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000276")]
		private readonly GroupCollection _collection; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000277")]
		private int _index; //Field offset: 0x18

		[Token(Token = "0x1700009E")]
		public override Group Current
		{
			[Address(RVA = "0x16E6890", Offset = "0x16E6890", Length = "0x8C")]
			[Token(Token = "0x60002FD")]
			 get { } //Length: 140
		}

		[Token(Token = "0x1700009F")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x16E691C", Offset = "0x16E691C", Length = "0x4")]
			[Token(Token = "0x60002FE")]
			private get { } //Length: 4
		}

		[Address(RVA = "0x16E5B68", Offset = "0x16E5B68", Length = "0x30")]
		[Token(Token = "0x60002FB")]
		internal Enumerator(GroupCollection collection) { }

		[Address(RVA = "0x16E6890", Offset = "0x16E6890", Length = "0x8C")]
		[Token(Token = "0x60002FD")]
		public override Group get_Current() { }

		[Address(RVA = "0x16E684C", Offset = "0x16E684C", Length = "0x44")]
		[Token(Token = "0x60002FC")]
		public override bool MoveNext() { }

		[Address(RVA = "0x16E691C", Offset = "0x16E691C", Length = "0x4")]
		[Token(Token = "0x60002FE")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x16E6920", Offset = "0x16E6920", Length = "0xC")]
		[Token(Token = "0x60002FF")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x16E692C", Offset = "0x16E692C", Length = "0x4")]
		[Token(Token = "0x6000300")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000273")]
	private readonly Match _match; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000274")]
	private readonly Hashtable _captureMap; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000275")]
	private Group[] _groups; //Field offset: 0x20

	[Token(Token = "0x17000096")]
	public override int Count
	{
		[Address(RVA = "0x16E57F4", Offset = "0x16E57F4", Length = "0x24")]
		[Token(Token = "0x60002DC")]
		 get { } //Length: 36
	}

	[Token(Token = "0x17000095")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x16E57EC", Offset = "0x16E57EC", Length = "0x8")]
		[Token(Token = "0x60002DB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000099")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x16E5EE0", Offset = "0x16E5EE0", Length = "0x8")]
		[Token(Token = "0x60002E3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000097")]
	public override Group Item
	{
		[Address(RVA = "0x16E5818", Offset = "0x16E5818", Length = "0x4")]
		[Token(Token = "0x60002DD")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000098")]
	public Group Item
	{
		[Address(RVA = "0x16E5920", Offset = "0x16E5920", Length = "0x90")]
		[Token(Token = "0x60002DE")]
		 get { } //Length: 144
	}

	[Token(Token = "0x1700009A")]
	public override object SyncRoot
	{
		[Address(RVA = "0x16E5EE8", Offset = "0x16E5EE8", Length = "0x8")]
		[Token(Token = "0x60002E4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700009B")]
	private override Group System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.Item
	{
		[Address(RVA = "0x16E6270", Offset = "0x16E6270", Length = "0x4")]
		[Token(Token = "0x60002EA")]
		private get { } //Length: 4
		[Address(RVA = "0x16E6274", Offset = "0x16E6274", Length = "0x4C")]
		[Token(Token = "0x60002EB")]
		private set { } //Length: 76
	}

	[Token(Token = "0x1700009C")]
	private override bool System.Collections.IList.IsFixedSize
	{
		[Address(RVA = "0x16E6724", Offset = "0x16E6724", Length = "0x8")]
		[Token(Token = "0x60002F5")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700009D")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0x16E67C4", Offset = "0x16E67C4", Length = "0x4")]
		[Token(Token = "0x60002F8")]
		private get { } //Length: 4
		[Address(RVA = "0x16E67C8", Offset = "0x16E67C8", Length = "0x4C")]
		[Token(Token = "0x60002F9")]
		private set { } //Length: 76
	}

	[Address(RVA = "0x16E57C0", Offset = "0x16E57C0", Length = "0x2C")]
	[Token(Token = "0x60002DA")]
	internal GroupCollection(Match match, Hashtable caps) { }

	[Address(RVA = "0x16E6814", Offset = "0x16E6814", Length = "0x38")]
	[Token(Token = "0x60002FA")]
	internal GroupCollection() { }

	[Address(RVA = "0x16E5EF0", Offset = "0x16E5EF0", Length = "0xB8")]
	[Token(Token = "0x60002E5")]
	public override void CopyTo(Array array, int arrayIndex) { }

	[Address(RVA = "0x16E5FA8", Offset = "0x16E5FA8", Length = "0x178")]
	[Token(Token = "0x60002E6")]
	public override void CopyTo(Group[] array, int arrayIndex) { }

	[Address(RVA = "0x16E57F4", Offset = "0x16E57F4", Length = "0x24")]
	[Token(Token = "0x60002DC")]
	public override int get_Count() { }

	[Address(RVA = "0x16E57EC", Offset = "0x16E57EC", Length = "0x8")]
	[Token(Token = "0x60002DB")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x16E5EE0", Offset = "0x16E5EE0", Length = "0x8")]
	[Token(Token = "0x60002E3")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x16E5818", Offset = "0x16E5818", Length = "0x4")]
	[Token(Token = "0x60002DD")]
	public override Group get_Item(int groupnum) { }

	[Address(RVA = "0x16E5920", Offset = "0x16E5920", Length = "0x90")]
	[Token(Token = "0x60002DE")]
	public Group get_Item(string groupname) { }

	[Address(RVA = "0x16E5EE8", Offset = "0x16E5EE8", Length = "0x8")]
	[Token(Token = "0x60002E4")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x16E5B04", Offset = "0x16E5B04", Length = "0x64")]
	[Token(Token = "0x60002DF")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x16E581C", Offset = "0x16E581C", Length = "0x104")]
	[Token(Token = "0x60002E1")]
	private Group GetGroup(int groupnum) { }

	[Address(RVA = "0x16E5BFC", Offset = "0x16E5BFC", Length = "0x1BC")]
	[Token(Token = "0x60002E2")]
	private Group GetGroupImpl(int groupnum) { }

	[Address(RVA = "0x16E62C0", Offset = "0x16E62C0", Length = "0x4C")]
	[Token(Token = "0x60002EC")]
	private override void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Group>.Add(Group item) { }

	[Address(RVA = "0x16E630C", Offset = "0x16E630C", Length = "0x4C")]
	[Token(Token = "0x60002ED")]
	private override void System.Collections.Generic.ICollection<System.Text.RegularExpressions.Group>.Clear() { }

	[Address(RVA = "0x16E6358", Offset = "0x16E6358", Length = "0xB4")]
	[Token(Token = "0x60002EE")]
	private override bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Group>.Contains(Group item) { }

	[Address(RVA = "0x16E640C", Offset = "0x16E640C", Length = "0x4C")]
	[Token(Token = "0x60002EF")]
	private override bool System.Collections.Generic.ICollection<System.Text.RegularExpressions.Group>.Remove(Group item) { }

	[Address(RVA = "0x16E5B98", Offset = "0x16E5B98", Length = "0x64")]
	[Token(Token = "0x60002E0")]
	private override IEnumerator<Group> System.Collections.Generic.IEnumerable<System.Text.RegularExpressions.Group>.GetEnumerator() { }

	[Address(RVA = "0x16E6270", Offset = "0x16E6270", Length = "0x4")]
	[Token(Token = "0x60002EA")]
	private override Group System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.get_Item(int index) { }

	[Address(RVA = "0x16E6120", Offset = "0x16E6120", Length = "0xB8")]
	[Token(Token = "0x60002E7")]
	private override int System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.IndexOf(Group item) { }

	[Address(RVA = "0x16E61D8", Offset = "0x16E61D8", Length = "0x4C")]
	[Token(Token = "0x60002E8")]
	private override void System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.Insert(int index, Group item) { }

	[Address(RVA = "0x16E6224", Offset = "0x16E6224", Length = "0x4C")]
	[Token(Token = "0x60002E9")]
	private override void System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.RemoveAt(int index) { }

	[Address(RVA = "0x16E6274", Offset = "0x16E6274", Length = "0x4C")]
	[Token(Token = "0x60002EB")]
	private override void System.Collections.Generic.IList<System.Text.RegularExpressions.Group>.set_Item(int index, Group value) { }

	[Address(RVA = "0x16E6458", Offset = "0x16E6458", Length = "0x4C")]
	[Token(Token = "0x60002F0")]
	private override int System.Collections.IList.Add(object value) { }

	[Address(RVA = "0x16E64A4", Offset = "0x16E64A4", Length = "0x4C")]
	[Token(Token = "0x60002F1")]
	private override void System.Collections.IList.Clear() { }

	[Address(RVA = "0x16E64F0", Offset = "0x16E64F0", Length = "0xF4")]
	[Token(Token = "0x60002F2")]
	private override bool System.Collections.IList.Contains(object value) { }

	[Address(RVA = "0x16E6724", Offset = "0x16E6724", Length = "0x8")]
	[Token(Token = "0x60002F5")]
	private override bool System.Collections.IList.get_IsFixedSize() { }

	[Address(RVA = "0x16E67C4", Offset = "0x16E67C4", Length = "0x4")]
	[Token(Token = "0x60002F8")]
	private override object System.Collections.IList.get_Item(int index) { }

	[Address(RVA = "0x16E65E4", Offset = "0x16E65E4", Length = "0xF4")]
	[Token(Token = "0x60002F3")]
	private override int System.Collections.IList.IndexOf(object value) { }

	[Address(RVA = "0x16E66D8", Offset = "0x16E66D8", Length = "0x4C")]
	[Token(Token = "0x60002F4")]
	private override void System.Collections.IList.Insert(int index, object value) { }

	[Address(RVA = "0x16E672C", Offset = "0x16E672C", Length = "0x4C")]
	[Token(Token = "0x60002F6")]
	private override void System.Collections.IList.Remove(object value) { }

	[Address(RVA = "0x16E6778", Offset = "0x16E6778", Length = "0x4C")]
	[Token(Token = "0x60002F7")]
	private override void System.Collections.IList.RemoveAt(int index) { }

	[Address(RVA = "0x16E67C8", Offset = "0x16E67C8", Length = "0x4C")]
	[Token(Token = "0x60002F9")]
	private override void System.Collections.IList.set_Item(int index, object value) { }

}

