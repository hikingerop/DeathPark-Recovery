namespace System.Collections;

[DefaultMember("Item")]
[Token(Token = "0x200057F")]
internal class ListDictionaryInternal : IDictionary, ICollection, IEnumerable
{
	[Token(Token = "0x2000583")]
	private class DictionaryNode
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001716")]
		public object key; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001717")]
		public object value; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001718")]
		public DictionaryNode next; //Field offset: 0x20

		[Address(RVA = "0x1245730", Offset = "0x1245730", Length = "0x8")]
		[Token(Token = "0x60028A8")]
		public DictionaryNode() { }

	}

	[Token(Token = "0x2000580")]
	private class NodeEnumerator : IDictionaryEnumerator, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400170B")]
		private ListDictionaryInternal list; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400170C")]
		private DictionaryNode current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400170D")]
		private int version; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400170E")]
		private bool start; //Field offset: 0x24

		[Token(Token = "0x1700061F")]
		public override object Current
		{
			[Address(RVA = "0x1245EE8", Offset = "0x1245EE8", Length = "0x64")]
			[Token(Token = "0x6002898")]
			 get { } //Length: 100
		}

		[Token(Token = "0x17000620")]
		public override DictionaryEntry Entry
		{
			[Address(RVA = "0x1245F4C", Offset = "0x1245F4C", Length = "0x5C")]
			[Token(Token = "0x6002899")]
			 get { } //Length: 92
		}

		[Token(Token = "0x17000621")]
		public override object Key
		{
			[Address(RVA = "0x1245FA8", Offset = "0x1245FA8", Length = "0x5C")]
			[Token(Token = "0x600289A")]
			 get { } //Length: 92
		}

		[Token(Token = "0x17000622")]
		public override object Value
		{
			[Address(RVA = "0x1246004", Offset = "0x1246004", Length = "0x5C")]
			[Token(Token = "0x600289B")]
			 get { } //Length: 92
		}

		[Address(RVA = "0x1245D4C", Offset = "0x1245D4C", Length = "0x44")]
		[Token(Token = "0x6002897")]
		public NodeEnumerator(ListDictionaryInternal list) { }

		[Address(RVA = "0x1245EE8", Offset = "0x1245EE8", Length = "0x64")]
		[Token(Token = "0x6002898")]
		public override object get_Current() { }

		[Address(RVA = "0x1245F4C", Offset = "0x1245F4C", Length = "0x5C")]
		[Token(Token = "0x6002899")]
		public override DictionaryEntry get_Entry() { }

		[Address(RVA = "0x1245FA8", Offset = "0x1245FA8", Length = "0x5C")]
		[Token(Token = "0x600289A")]
		public override object get_Key() { }

		[Address(RVA = "0x1246004", Offset = "0x1246004", Length = "0x5C")]
		[Token(Token = "0x600289B")]
		public override object get_Value() { }

		[Address(RVA = "0x1246060", Offset = "0x1246060", Length = "0x9C")]
		[Token(Token = "0x600289C")]
		public override bool MoveNext() { }

		[Address(RVA = "0x12460FC", Offset = "0x12460FC", Length = "0x7C")]
		[Token(Token = "0x600289D")]
		public override void Reset() { }

	}

	[Token(Token = "0x2000581")]
	private class NodeKeyValueCollection : ICollection, IEnumerable
	{
		[Token(Token = "0x2000582")]
		private class NodeKeyValueEnumerator : IEnumerator
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4001711")]
			private ListDictionaryInternal list; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4001712")]
			private DictionaryNode current; //Field offset: 0x18
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4001713")]
			private int version; //Field offset: 0x20
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4001714")]
			private bool isKeys; //Field offset: 0x24
			[FieldOffset(Offset = "0x25")]
			[Token(Token = "0x4001715")]
			private bool start; //Field offset: 0x25

			[Token(Token = "0x17000626")]
			public override object Current
			{
				[Address(RVA = "0x1246438", Offset = "0x1246438", Length = "0x70")]
				[Token(Token = "0x60028A5")]
				 get { } //Length: 112
			}

			[Address(RVA = "0x12463EC", Offset = "0x12463EC", Length = "0x4C")]
			[Token(Token = "0x60028A4")]
			public NodeKeyValueEnumerator(ListDictionaryInternal list, bool isKeys) { }

			[Address(RVA = "0x1246438", Offset = "0x1246438", Length = "0x70")]
			[Token(Token = "0x60028A5")]
			public override object get_Current() { }

			[Address(RVA = "0x12464A8", Offset = "0x12464A8", Length = "0x9C")]
			[Token(Token = "0x60028A6")]
			public override bool MoveNext() { }

			[Address(RVA = "0x1246544", Offset = "0x1246544", Length = "0x7C")]
			[Token(Token = "0x60028A7")]
			public override void Reset() { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400170F")]
		private ListDictionaryInternal list; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001710")]
		private bool isKeys; //Field offset: 0x18

		[Token(Token = "0x17000623")]
		private override int System.Collections.ICollection.Count
		{
			[Address(RVA = "0x1246334", Offset = "0x1246334", Length = "0x38")]
			[Token(Token = "0x60028A0")]
			private get { } //Length: 56
		}

		[Token(Token = "0x17000624")]
		private override bool System.Collections.ICollection.IsSynchronized
		{
			[Address(RVA = "0x124636C", Offset = "0x124636C", Length = "0x8")]
			[Token(Token = "0x60028A1")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000625")]
		private override object System.Collections.ICollection.SyncRoot
		{
			[Address(RVA = "0x1246374", Offset = "0x1246374", Length = "0x14")]
			[Token(Token = "0x60028A2")]
			private get { } //Length: 20
		}

		[Address(RVA = "0x12457A4", Offset = "0x12457A4", Length = "0x30")]
		[Token(Token = "0x600289E")]
		public NodeKeyValueCollection(ListDictionaryInternal list, bool isKeys) { }

		[Address(RVA = "0x1246178", Offset = "0x1246178", Length = "0x1BC")]
		[Token(Token = "0x600289F")]
		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		[Address(RVA = "0x1246334", Offset = "0x1246334", Length = "0x38")]
		[Token(Token = "0x60028A0")]
		private override int System.Collections.ICollection.get_Count() { }

		[Address(RVA = "0x124636C", Offset = "0x124636C", Length = "0x8")]
		[Token(Token = "0x60028A1")]
		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		[Address(RVA = "0x1246374", Offset = "0x1246374", Length = "0x14")]
		[Token(Token = "0x60028A2")]
		private override object System.Collections.ICollection.get_SyncRoot() { }

		[Address(RVA = "0x1246388", Offset = "0x1246388", Length = "0x64")]
		[Token(Token = "0x60028A3")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001707")]
	private DictionaryNode head; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001708")]
	private int version; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4001709")]
	private int count; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400170A")]
	private object _syncRoot; //Field offset: 0x20

	[Token(Token = "0x17000619")]
	public override int Count
	{
		[Address(RVA = "0x1245738", Offset = "0x1245738", Length = "0x8")]
		[Token(Token = "0x600288A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700061B")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x12457D4", Offset = "0x12457D4", Length = "0x8")]
		[Token(Token = "0x600288C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700061C")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x12457DC", Offset = "0x12457DC", Length = "0x8")]
		[Token(Token = "0x600288D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000618")]
	public override object Item
	{
		[Address(RVA = "0x1245538", Offset = "0x1245538", Length = "0xB4")]
		[Token(Token = "0x6002888")]
		 get { } //Length: 180
		[Address(RVA = "0x12455EC", Offset = "0x12455EC", Length = "0x144")]
		[Token(Token = "0x6002889")]
		 set { } //Length: 324
	}

	[Token(Token = "0x1700061A")]
	public override ICollection Keys
	{
		[Address(RVA = "0x1245740", Offset = "0x1245740", Length = "0x64")]
		[Token(Token = "0x600288B")]
		 get { } //Length: 100
	}

	[Token(Token = "0x1700061D")]
	public override object SyncRoot
	{
		[Address(RVA = "0x12457E4", Offset = "0x12457E4", Length = "0x70")]
		[Token(Token = "0x600288E")]
		 get { } //Length: 112
	}

	[Token(Token = "0x1700061E")]
	public override ICollection Values
	{
		[Address(RVA = "0x1245854", Offset = "0x1245854", Length = "0x60")]
		[Token(Token = "0x600288F")]
		 get { } //Length: 96
	}

	[Address(RVA = "0x1245530", Offset = "0x1245530", Length = "0x8")]
	[Token(Token = "0x6002887")]
	public ListDictionaryInternal() { }

	[Address(RVA = "0x12458B4", Offset = "0x12458B4", Length = "0x1A0")]
	[Token(Token = "0x6002890")]
	public override void Add(object key, object value) { }

	[Address(RVA = "0x1245A54", Offset = "0x1245A54", Length = "0x14")]
	[Token(Token = "0x6002891")]
	public override void Clear() { }

	[Address(RVA = "0x1245A68", Offset = "0x1245A68", Length = "0xB4")]
	[Token(Token = "0x6002892")]
	public override bool Contains(object key) { }

	[Address(RVA = "0x1245B1C", Offset = "0x1245B1C", Length = "0x1D8")]
	[Token(Token = "0x6002893")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x1245738", Offset = "0x1245738", Length = "0x8")]
	[Token(Token = "0x600288A")]
	public override int get_Count() { }

	[Address(RVA = "0x12457D4", Offset = "0x12457D4", Length = "0x8")]
	[Token(Token = "0x600288C")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x12457DC", Offset = "0x12457DC", Length = "0x8")]
	[Token(Token = "0x600288D")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x1245538", Offset = "0x1245538", Length = "0xB4")]
	[Token(Token = "0x6002888")]
	public override object get_Item(object key) { }

	[Address(RVA = "0x1245740", Offset = "0x1245740", Length = "0x64")]
	[Token(Token = "0x600288B")]
	public override ICollection get_Keys() { }

	[Address(RVA = "0x12457E4", Offset = "0x12457E4", Length = "0x70")]
	[Token(Token = "0x600288E")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x1245854", Offset = "0x1245854", Length = "0x60")]
	[Token(Token = "0x600288F")]
	public override ICollection get_Values() { }

	[Address(RVA = "0x1245CF4", Offset = "0x1245CF4", Length = "0x58")]
	[Token(Token = "0x6002894")]
	public override IDictionaryEnumerator GetEnumerator() { }

	[Address(RVA = "0x1245DE8", Offset = "0x1245DE8", Length = "0x100")]
	[Token(Token = "0x6002896")]
	public override void Remove(object key) { }

	[Address(RVA = "0x12455EC", Offset = "0x12455EC", Length = "0x144")]
	[Token(Token = "0x6002889")]
	public override void set_Item(object key, object value) { }

	[Address(RVA = "0x1245D90", Offset = "0x1245D90", Length = "0x58")]
	[Token(Token = "0x6002895")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

