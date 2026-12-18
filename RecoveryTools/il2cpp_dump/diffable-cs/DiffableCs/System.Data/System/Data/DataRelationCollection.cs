namespace System.Data;

[DefaultEvent("CollectionChanged")]
[DefaultMember("Item")]
[DefaultProperty("Table")]
[Token(Token = "0x2000037")]
public abstract class DataRelationCollection : InternalDataCollectionBase
{
	[DefaultMember("Item")]
	[Token(Token = "0x2000039")]
	public sealed class DataSetRelationCollection : DataRelationCollection
	{
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000130")]
		private readonly DataSet _dataSet; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000131")]
		private readonly ArrayList _relations; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000132")]
		private DataRelation[] _delayLoadingRelations; //Field offset: 0x48

		[Token(Token = "0x170000AB")]
		public virtual DataRelation Item
		{
			[Address(RVA = "0x147B658", Offset = "0x147B658", Length = "0x100")]
			[Token(Token = "0x600041D")]
			 get { } //Length: 256
		}

		[Token(Token = "0x170000AC")]
		public virtual DataRelation Item
		{
			[Address(RVA = "0x147B758", Offset = "0x147B758", Length = "0xEC")]
			[Token(Token = "0x600041E")]
			 get { } //Length: 236
		}

		[Token(Token = "0x170000AA")]
		protected virtual ArrayList List
		{
			[Address(RVA = "0x147B614", Offset = "0x147B614", Length = "0x8")]
			[Token(Token = "0x600041A")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x147B584", Offset = "0x147B584", Length = "0x90")]
		[Token(Token = "0x6000419")]
		internal DataSetRelationCollection(DataSet dataSet) { }

		[Address(RVA = "0x147B844", Offset = "0x147B844", Length = "0x588")]
		[Token(Token = "0x600041F")]
		protected virtual void AddCore(DataRelation relation) { }

		[Address(RVA = "0x147B61C", Offset = "0x147B61C", Length = "0x34")]
		[Token(Token = "0x600041B")]
		public virtual void Clear() { }

		[Address(RVA = "0x147B658", Offset = "0x147B658", Length = "0x100")]
		[Token(Token = "0x600041D")]
		public virtual DataRelation get_Item(int index) { }

		[Address(RVA = "0x147B758", Offset = "0x147B758", Length = "0xEC")]
		[Token(Token = "0x600041E")]
		public virtual DataRelation get_Item(string name) { }

		[Address(RVA = "0x147B614", Offset = "0x147B614", Length = "0x8")]
		[Token(Token = "0x600041A")]
		protected virtual ArrayList get_List() { }

		[Address(RVA = "0x147B650", Offset = "0x147B650", Length = "0x8")]
		[Token(Token = "0x600041C")]
		protected virtual DataSet GetDataSet() { }

		[Address(RVA = "0x147BDCC", Offset = "0x147BDCC", Length = "0x234")]
		[Token(Token = "0x6000420")]
		protected virtual void RemoveCore(DataRelation relation) { }

	}

	[DefaultMember("Item")]
	[Token(Token = "0x2000038")]
	public sealed class DataTableRelationCollection : DataRelationCollection
	{
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400012C")]
		private readonly DataTable _table; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400012D")]
		private readonly ArrayList _relations; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400012E")]
		private readonly bool _fParentCollection; //Field offset: 0x48
		[CompilerGenerated]
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400012F")]
		private CollectionChangeEventHandler RelationPropertyChanged; //Field offset: 0x50

		[Token(Token = "0x14000004")]
		internal event CollectionChangeEventHandler RelationPropertyChanged
		{
			[Address(RVA = "0x147B1A0", Offset = "0x147B1A0", Length = "0x9C")]
			[CompilerGenerated]
			[Token(Token = "0x6000413")]
			internal add { } //Length: 156
			[Address(RVA = "0x147B23C", Offset = "0x147B23C", Length = "0x9C")]
			[CompilerGenerated]
			[Token(Token = "0x6000414")]
			internal remove { } //Length: 156
		}

		[Token(Token = "0x170000A8")]
		public virtual DataRelation Item
		{
			[Address(RVA = "0x147AFB4", Offset = "0x147AFB4", Length = "0x100")]
			[Token(Token = "0x6000411")]
			 get { } //Length: 256
		}

		[Token(Token = "0x170000A9")]
		public virtual DataRelation Item
		{
			[Address(RVA = "0x147B0B4", Offset = "0x147B0B4", Length = "0xEC")]
			[Token(Token = "0x6000412")]
			 get { } //Length: 236
		}

		[Token(Token = "0x170000A7")]
		protected virtual ArrayList List
		{
			[Address(RVA = "0x147AF44", Offset = "0x147AF44", Length = "0x8")]
			[Token(Token = "0x600040E")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x147AEA0", Offset = "0x147AEA0", Length = "0xA4")]
		[Token(Token = "0x600040D")]
		internal DataTableRelationCollection(DataTable table, bool fParentCollection) { }

		[Address(RVA = "0x147B1A0", Offset = "0x147B1A0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000413")]
		internal void add_RelationPropertyChanged(CollectionChangeEventHandler value) { }

		[Address(RVA = "0x147B2D8", Offset = "0x147B2D8", Length = "0x48")]
		[Token(Token = "0x6000415")]
		private void AddCache(DataRelation relation) { }

		[Address(RVA = "0x147B320", Offset = "0x147B320", Length = "0xC8")]
		[Token(Token = "0x6000416")]
		protected virtual void AddCore(DataRelation relation) { }

		[Address(RVA = "0x147AF4C", Offset = "0x147AF4C", Length = "0x44")]
		[Token(Token = "0x600040F")]
		private void EnsureDataSet() { }

		[Address(RVA = "0x147AFB4", Offset = "0x147AFB4", Length = "0x100")]
		[Token(Token = "0x6000411")]
		public virtual DataRelation get_Item(int index) { }

		[Address(RVA = "0x147B0B4", Offset = "0x147B0B4", Length = "0xEC")]
		[Token(Token = "0x6000412")]
		public virtual DataRelation get_Item(string name) { }

		[Address(RVA = "0x147AF44", Offset = "0x147AF44", Length = "0x8")]
		[Token(Token = "0x600040E")]
		protected virtual ArrayList get_List() { }

		[Address(RVA = "0x147AF90", Offset = "0x147AF90", Length = "0x24")]
		[Token(Token = "0x6000410")]
		protected virtual DataSet GetDataSet() { }

		[Address(RVA = "0x147B23C", Offset = "0x147B23C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000414")]
		internal void remove_RelationPropertyChanged(CollectionChangeEventHandler value) { }

		[Address(RVA = "0x147B3E8", Offset = "0x147B3E8", Length = "0xD4")]
		[Token(Token = "0x6000417")]
		private void RemoveCache(DataRelation relation) { }

		[Address(RVA = "0x147B4BC", Offset = "0x147B4BC", Length = "0xC8")]
		[Token(Token = "0x6000418")]
		protected virtual void RemoveCore(DataRelation relation) { }

	}

	[Token(Token = "0x400012A")]
	private static int s_objectTypeCount; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000126")]
	private DataRelation _inTransition; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000127")]
	private int _defaultNameIndex; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000128")]
	private CollectionChangeEventHandler _onCollectionChangedDelegate; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000129")]
	private CollectionChangeEventHandler _onCollectionChangingDelegate; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400012B")]
	private readonly int _objectID; //Field offset: 0x30

	[Token(Token = "0x14000003")]
	public event CollectionChangeEventHandler CollectionChanged
	{
		[Address(RVA = "0x1479ED8", Offset = "0x1479ED8", Length = "0x100")]
		[Token(Token = "0x60003FD")]
		 add { } //Length: 256
		[Address(RVA = "0x1479FD8", Offset = "0x1479FD8", Length = "0x100")]
		[Token(Token = "0x60003FE")]
		 remove { } //Length: 256
	}

	[Token(Token = "0x170000A5")]
	public abstract DataRelation Item
	{
		[Token(Token = "0x60003F9")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000A6")]
	public abstract DataRelation Item
	{
		[Token(Token = "0x60003FA")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000A4")]
	internal int ObjectID
	{
		[Address(RVA = "0x14799FC", Offset = "0x14799FC", Length = "0x8")]
		[Token(Token = "0x60003F8")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x147AE0C", Offset = "0x147AE0C", Length = "0x94")]
	[Token(Token = "0x600040C")]
	protected DataRelationCollection() { }

	[Address(RVA = "0x1479A04", Offset = "0x1479A04", Length = "0x25C")]
	[Token(Token = "0x60003FB")]
	public void Add(DataRelation relation) { }

	[Address(RVA = "0x1479ED8", Offset = "0x1479ED8", Length = "0x100")]
	[Token(Token = "0x60003FD")]
	public void add_CollectionChanged(CollectionChangeEventHandler value) { }

	[Address(RVA = "0x1479C60", Offset = "0x1479C60", Length = "0x278")]
	[Token(Token = "0x60003FC")]
	protected override void AddCore(DataRelation relation) { }

	[Address(RVA = "0x147A0D8", Offset = "0x147A0D8", Length = "0x24")]
	[Token(Token = "0x60003FF")]
	internal string AssignName() { }

	[Address(RVA = "0x147A1B4", Offset = "0x147A1B4", Length = "0x228")]
	[Token(Token = "0x6000400")]
	public override void Clear() { }

	[Address(RVA = "0x147A3DC", Offset = "0x147A3DC", Length = "0x18")]
	[Token(Token = "0x6000401")]
	public override bool Contains(string name) { }

	[Token(Token = "0x60003F9")]
	public abstract DataRelation get_Item(int index) { }

	[Token(Token = "0x60003FA")]
	public abstract DataRelation get_Item(string name) { }

	[Address(RVA = "0x14799FC", Offset = "0x14799FC", Length = "0x8")]
	[Token(Token = "0x60003F8")]
	internal int get_ObjectID() { }

	[Token(Token = "0x6000403")]
	protected abstract DataSet GetDataSet() { }

	[Address(RVA = "0x147A3F4", Offset = "0x147A3F4", Length = "0x178")]
	[Token(Token = "0x6000402")]
	internal int InternalIndexOf(string name) { }

	[Address(RVA = "0x147A0FC", Offset = "0x147A0FC", Length = "0xB8")]
	[Token(Token = "0x6000404")]
	private string MakeName(int index) { }

	[Address(RVA = "0x147A56C", Offset = "0x147A56C", Length = "0xD8")]
	[Token(Token = "0x6000405")]
	protected override void OnCollectionChanged(CollectionChangeEventArgs ccevent) { }

	[Address(RVA = "0x147A644", Offset = "0x147A644", Length = "0xD8")]
	[Token(Token = "0x6000406")]
	protected override void OnCollectionChanging(CollectionChangeEventArgs ccevent) { }

	[Address(RVA = "0x147A71C", Offset = "0x147A71C", Length = "0x1CC")]
	[Token(Token = "0x6000407")]
	internal void RegisterName(string name) { }

	[Address(RVA = "0x147A8E8", Offset = "0x147A8E8", Length = "0x1B8")]
	[Token(Token = "0x6000408")]
	public void Remove(DataRelation relation) { }

	[Address(RVA = "0x1479FD8", Offset = "0x1479FD8", Length = "0x100")]
	[Token(Token = "0x60003FE")]
	public void remove_CollectionChanged(CollectionChangeEventHandler value) { }

	[Address(RVA = "0x147AAA0", Offset = "0x147AAA0", Length = "0x74")]
	[Token(Token = "0x6000409")]
	public void RemoveAt(int index) { }

	[Address(RVA = "0x147AB14", Offset = "0x147AB14", Length = "0x1C4")]
	[Token(Token = "0x600040A")]
	protected override void RemoveCore(DataRelation relation) { }

	[Address(RVA = "0x147ACD8", Offset = "0x147ACD8", Length = "0x134")]
	[Token(Token = "0x600040B")]
	internal void UnregisterName(string name) { }

}

