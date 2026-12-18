namespace UnityEngine.UIElements;

[DefaultMember("Item")]
[Token(Token = "0x200010E")]
[UxmlObject]
public class Columns : ICollection<Column>, IEnumerable<Column>, IEnumerable, INotifyBindablePropertyChanged
{
	[CompilerGenerated]
	[Token(Token = "0x2000113")]
	private sealed class <>c
	{
		[Token(Token = "0x4000572")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000573")]
		public static Predicate<Column> <>9__87_0; //Field offset: 0x8

		[Address(RVA = "0x1C48990", Offset = "0x1C48990", Length = "0x5C")]
		[Token(Token = "0x60008AC")]
		private static <>c() { }

		[Address(RVA = "0x1C489EC", Offset = "0x1C489EC", Length = "0x8")]
		[Token(Token = "0x60008AD")]
		public <>c() { }

		[Address(RVA = "0x1C489F4", Offset = "0x1C489F4", Length = "0x14")]
		[Token(Token = "0x60008AE")]
		internal bool <UpdateVisibleColumns>b__87_0(Column c) { }

	}

	[Token(Token = "0x200010F")]
	internal enum StretchMode
	{
		Grow = 0,
		GrowAndFill = 1,
	}

	[Obsolete("UxmlObjectFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000111")]
	public class UxmlObjectFactory : UxmlObjectFactory<Columns>
	{

		[Address(RVA = "0x1C48948", Offset = "0x1C48948", Length = "0x48")]
		[Token(Token = "0x60008A9")]
		public UxmlObjectFactory() { }

	}

	[Obsolete("UxmlObjectFactory<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000110")]
	public class UxmlObjectFactory : UxmlObjectFactory<T, UxmlObjectTraits`1<T>>
	{

		[Address(RVA = "0x108269C", Offset = "0x108269C", Length = "0x1C")]
		[Token(Token = "0x60008A8")]
		public UxmlObjectFactory`1() { }

	}

	[Obsolete("UxmlObjectTraits<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000112")]
	public class UxmlObjectTraits : UxmlObjectTraits<T>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400056C")]
		private readonly UxmlStringAttributeDescription m_PrimaryColumnName; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400056D")]
		private readonly UxmlEnumAttributeDescription<StretchMode> m_StretchMode; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400056E")]
		private readonly UxmlBoolAttributeDescription m_Reorderable; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400056F")]
		private readonly UxmlBoolAttributeDescription m_Resizable; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000570")]
		private readonly UxmlBoolAttributeDescription m_ResizePreview; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000571")]
		private readonly UxmlObjectListAttributeDescription<Column> m_Columns; //Field offset: 0x0

		[Address(RVA = "0x1083C3C", Offset = "0x1083C3C", Length = "0x258")]
		[Token(Token = "0x60008AB")]
		public UxmlObjectTraits`1() { }

		[Address(RVA = "0x1083878", Offset = "0x1083878", Length = "0x3C4")]
		[Token(Token = "0x60008AA")]
		public virtual void Init(ref T obj, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000554")]
	private static readonly BindingId primaryColumnNameProperty; //Field offset: 0x0
	[Token(Token = "0x4000555")]
	private static readonly BindingId reorderableProperty; //Field offset: 0x98
	[Token(Token = "0x4000556")]
	private static readonly BindingId resizableProperty; //Field offset: 0x130
	[Token(Token = "0x4000557")]
	private static readonly BindingId resizePreviewProperty; //Field offset: 0x1C8
	[Token(Token = "0x4000558")]
	private static readonly BindingId stretchModeProperty; //Field offset: 0x260
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000559")]
	private IList<Column> m_Columns; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400055A")]
	private List<Column> m_DisplayColumns; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400055B")]
	private List<Column> m_VisibleColumns; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400055C")]
	private bool m_VisibleColumnsDirty; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400055D")]
	private StretchMode m_StretchMode; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400055E")]
	private bool m_Reorderable; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x400055F")]
	private bool m_Resizable; //Field offset: 0x31
	[FieldOffset(Offset = "0x32")]
	[Token(Token = "0x4000560")]
	private bool m_ResizePreview; //Field offset: 0x32
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000561")]
	private string m_PrimaryColumnName; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000562")]
	private EventHandler<BindablePropertyChangedEventArgs> propertyChanged; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000563")]
	private Action<ColumnsDataType> changed; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000564")]
	private Action<Column, Int32> columnAdded; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000565")]
	private Action<Column> columnRemoved; //Field offset: 0x58
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000566")]
	private Action<Column, ColumnDataType> columnChanged; //Field offset: 0x60
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000567")]
	private Action<Column> columnResized; //Field offset: 0x68
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000568")]
	private Action<Column, Int32, Int32> columnReordered; //Field offset: 0x70

	[Token(Token = "0x14000019")]
	internal event Action<ColumnsDataType> changed
	{
		[Address(RVA = "0x1C46C80", Offset = "0x1C46C80", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000880")]
		internal add { } //Length: 176
		[Address(RVA = "0x1C46D30", Offset = "0x1C46D30", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000881")]
		internal remove { } //Length: 176
	}

	[Token(Token = "0x1400001A")]
	internal event Action<Column, Int32> columnAdded
	{
		[Address(RVA = "0x1C4241C", Offset = "0x1C4241C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000884")]
		internal add { } //Length: 176
		[Address(RVA = "0x1C46E8C", Offset = "0x1C46E8C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000885")]
		internal remove { } //Length: 176
	}

	[Token(Token = "0x1400001C")]
	internal event Action<Column, ColumnDataType> columnChanged
	{
		[Address(RVA = "0x1C46FEC", Offset = "0x1C46FEC", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000888")]
		internal add { } //Length: 176
		[Address(RVA = "0x1C4709C", Offset = "0x1C4709C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000889")]
		internal remove { } //Length: 176
	}

	[Token(Token = "0x1400001B")]
	internal event Action<Column> columnRemoved
	{
		[Address(RVA = "0x1C424CC", Offset = "0x1C424CC", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000886")]
		internal add { } //Length: 176
		[Address(RVA = "0x1C46F3C", Offset = "0x1C46F3C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000887")]
		internal remove { } //Length: 176
	}

	[Token(Token = "0x1400001E")]
	internal event Action<Column, Int32, Int32> columnReordered
	{
		[Address(RVA = "0x1C4257C", Offset = "0x1C4257C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600088C")]
		internal add { } //Length: 176
		[Address(RVA = "0x1C472AC", Offset = "0x1C472AC", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600088D")]
		internal remove { } //Length: 176
	}

	[Token(Token = "0x1400001D")]
	internal event Action<Column> columnResized
	{
		[Address(RVA = "0x1C4714C", Offset = "0x1C4714C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600088A")]
		internal add { } //Length: 176
		[Address(RVA = "0x1C471FC", Offset = "0x1C471FC", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600088B")]
		internal remove { } //Length: 176
	}

	[Token(Token = "0x14000018")]
	public override event EventHandler<BindablePropertyChangedEventArgs> propertyChanged
	{
		[Address(RVA = "0x1C46544", Offset = "0x1C46544", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000874")]
		 add { } //Length: 176
		[Address(RVA = "0x1C465F4", Offset = "0x1C465F4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000875")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x17000175")]
	public override int Count
	{
		[Address(RVA = "0x1C4237C", Offset = "0x1C4237C", Length = "0xA0")]
		[Token(Token = "0x600089A")]
		 get { } //Length: 160
	}

	[Token(Token = "0x17000172")]
	internal IEnumerable<Column> displayList
	{
		[Address(RVA = "0x1C40950", Offset = "0x1C40950", Length = "0x18")]
		[Token(Token = "0x600087E")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000176")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x1C48284", Offset = "0x1C48284", Length = "0xA4")]
		[Token(Token = "0x600089B")]
		 get { } //Length: 164
	}

	[Token(Token = "0x17000177")]
	public Column Item
	{
		[Address(RVA = "0x1C421F0", Offset = "0x1C421F0", Length = "0xA8")]
		[Token(Token = "0x600089E")]
		 get { } //Length: 168
	}

	[Token(Token = "0x17000178")]
	public Column Item
	{
		[Address(RVA = "0x1C48328", Offset = "0x1C48328", Length = "0x2E8")]
		[Token(Token = "0x600089F")]
		 get { } //Length: 744
	}

	[CreateProperty]
	[Token(Token = "0x1700016E")]
	public string primaryColumnName
	{
		[Address(RVA = "0x1C466A4", Offset = "0x1C466A4", Length = "0x8")]
		[Token(Token = "0x6000876")]
		 get { } //Length: 8
		[Address(RVA = "0x1C466AC", Offset = "0x1C466AC", Length = "0xA4")]
		[Token(Token = "0x6000877")]
		 set { } //Length: 164
	}

	[CreateProperty]
	[Token(Token = "0x1700016F")]
	public bool reorderable
	{
		[Address(RVA = "0x1C467F8", Offset = "0x1C467F8", Length = "0x8")]
		[Token(Token = "0x6000878")]
		 get { } //Length: 8
		[Address(RVA = "0x1C46800", Offset = "0x1C46800", Length = "0xA4")]
		[Token(Token = "0x6000879")]
		 set { } //Length: 164
	}

	[CreateProperty]
	[Token(Token = "0x17000170")]
	public bool resizable
	{
		[Address(RVA = "0x1C468A4", Offset = "0x1C468A4", Length = "0x8")]
		[Token(Token = "0x600087A")]
		 get { } //Length: 8
		[Address(RVA = "0x1C468AC", Offset = "0x1C468AC", Length = "0xA4")]
		[Token(Token = "0x600087B")]
		 set { } //Length: 164
	}

	[CreateProperty]
	[Token(Token = "0x17000171")]
	public bool resizePreview
	{
		[Address(RVA = "0x1C46950", Offset = "0x1C46950", Length = "0x8")]
		[Token(Token = "0x600087C")]
		 get { } //Length: 8
		[Address(RVA = "0x1C46958", Offset = "0x1C46958", Length = "0xA4")]
		[Token(Token = "0x600087D")]
		 set { } //Length: 164
	}

	[CreateProperty]
	[Token(Token = "0x17000174")]
	public StretchMode stretchMode
	{
		[Address(RVA = "0x1C46DE0", Offset = "0x1C46DE0", Length = "0x8")]
		[Token(Token = "0x6000882")]
		 get { } //Length: 8
		[Address(RVA = "0x1C46DE8", Offset = "0x1C46DE8", Length = "0xA4")]
		[Token(Token = "0x6000883")]
		 set { } //Length: 164
	}

	[Token(Token = "0x17000173")]
	internal IEnumerable<Column> visibleList
	{
		[Address(RVA = "0x1C40A18", Offset = "0x1C40A18", Length = "0x18")]
		[Token(Token = "0x600087F")]
		internal get { } //Length: 24
	}

	[Address(RVA = "0x1C487A8", Offset = "0x1C487A8", Length = "0x1A0")]
	[Token(Token = "0x60008A7")]
	private static Columns() { }

	[Address(RVA = "0x1C48718", Offset = "0x1C48718", Length = "0x90")]
	[Token(Token = "0x60008A6")]
	public Columns() { }

	[Address(RVA = "0x1C473C8", Offset = "0x1C473C8", Length = "0xB4")]
	[Token(Token = "0x6000891")]
	public override void Add(Column item) { }

	[Address(RVA = "0x1C46C80", Offset = "0x1C46C80", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000880")]
	internal void add_changed(Action<ColumnsDataType> value) { }

	[Address(RVA = "0x1C4241C", Offset = "0x1C4241C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000884")]
	internal void add_columnAdded(Action<Column, Int32> value) { }

	[Address(RVA = "0x1C46FEC", Offset = "0x1C46FEC", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000888")]
	internal void add_columnChanged(Action<Column, ColumnDataType> value) { }

	[Address(RVA = "0x1C424CC", Offset = "0x1C424CC", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000886")]
	internal void add_columnRemoved(Action<Column> value) { }

	[Address(RVA = "0x1C4257C", Offset = "0x1C4257C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600088C")]
	internal void add_columnReordered(Action<Column, Int32, Int32> value) { }

	[Address(RVA = "0x1C4714C", Offset = "0x1C4714C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600088A")]
	internal void add_columnResized(Action<Column> value) { }

	[Address(RVA = "0x1C46544", Offset = "0x1C46544", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000874")]
	public override void add_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	[Address(RVA = "0x1C47724", Offset = "0x1C47724", Length = "0x19C")]
	[Token(Token = "0x6000892")]
	public override void Clear() { }

	[Address(RVA = "0x1C47BD0", Offset = "0x1C47BD0", Length = "0x2F0")]
	[Token(Token = "0x6000894")]
	public bool Contains(string name) { }

	[Address(RVA = "0x1C47B24", Offset = "0x1C47B24", Length = "0xAC")]
	[Token(Token = "0x6000893")]
	public override bool Contains(Column item) { }

	[Address(RVA = "0x1C47EC0", Offset = "0x1C47EC0", Length = "0xBC")]
	[Token(Token = "0x6000895")]
	public override void CopyTo(Column[] array, int arrayIndex) { }

	[Address(RVA = "0x1C481C8", Offset = "0x1C481C8", Length = "0xA0")]
	[Token(Token = "0x60008A2")]
	private void DirtyVisibleColumns() { }

	[Address(RVA = "0x1C4237C", Offset = "0x1C4237C", Length = "0xA0")]
	[Token(Token = "0x600089A")]
	public override int get_Count() { }

	[Address(RVA = "0x1C40950", Offset = "0x1C40950", Length = "0x18")]
	[Token(Token = "0x600087E")]
	internal IEnumerable<Column> get_displayList() { }

	[Address(RVA = "0x1C48284", Offset = "0x1C48284", Length = "0xA4")]
	[Token(Token = "0x600089B")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x1C421F0", Offset = "0x1C421F0", Length = "0xA8")]
	[Token(Token = "0x600089E")]
	public Column get_Item(int index) { }

	[Address(RVA = "0x1C48328", Offset = "0x1C48328", Length = "0x2E8")]
	[Token(Token = "0x600089F")]
	public Column get_Item(string name) { }

	[Address(RVA = "0x1C466A4", Offset = "0x1C466A4", Length = "0x8")]
	[Token(Token = "0x6000876")]
	public string get_primaryColumnName() { }

	[Address(RVA = "0x1C467F8", Offset = "0x1C467F8", Length = "0x8")]
	[Token(Token = "0x6000878")]
	public bool get_reorderable() { }

	[Address(RVA = "0x1C468A4", Offset = "0x1C468A4", Length = "0x8")]
	[Token(Token = "0x600087A")]
	public bool get_resizable() { }

	[Address(RVA = "0x1C46950", Offset = "0x1C46950", Length = "0x8")]
	[Token(Token = "0x600087C")]
	public bool get_resizePreview() { }

	[Address(RVA = "0x1C46DE0", Offset = "0x1C46DE0", Length = "0x8")]
	[Token(Token = "0x6000882")]
	public StretchMode get_stretchMode() { }

	[Address(RVA = "0x1C40A18", Offset = "0x1C40A18", Length = "0x18")]
	[Token(Token = "0x600087F")]
	internal IEnumerable<Column> get_visibleList() { }

	[Address(RVA = "0x1C44390", Offset = "0x1C44390", Length = "0xA0")]
	[Token(Token = "0x600088F")]
	public override IEnumerator<Column> GetEnumerator() { }

	[Address(RVA = "0x1C407F4", Offset = "0x1C407F4", Length = "0xAC")]
	[Token(Token = "0x600089C")]
	public int IndexOf(Column column) { }

	[Address(RVA = "0x1C469FC", Offset = "0x1C469FC", Length = "0x78")]
	[Token(Token = "0x60008A1")]
	private void InitOrderColumns() { }

	[Address(RVA = "0x1C4747C", Offset = "0x1C4747C", Length = "0x2A8")]
	[Token(Token = "0x600089D")]
	public void Insert(int index, Column column) { }

	[Address(RVA = "0x1C4735C", Offset = "0x1C4735C", Length = "0x68")]
	[Token(Token = "0x600088E")]
	public bool IsPrimary(Column column) { }

	[Address(RVA = "0x1C46750", Offset = "0x1C46750", Length = "0x2C")]
	[Token(Token = "0x60008A4")]
	private void NotifyChange(ColumnsDataType type) { }

	[Address(RVA = "0x1C4677C", Offset = "0x1C4677C", Length = "0x7C")]
	[Token(Token = "0x60008A5")]
	private void NotifyPropertyChanged(in BindingId property) { }

	[Address(RVA = "0x1C4816C", Offset = "0x1C4816C", Length = "0x5C")]
	[Token(Token = "0x6000898")]
	private void OnColumnChanged(Column column, ColumnDataType type) { }

	[Address(RVA = "0x1C48268", Offset = "0x1C48268", Length = "0x1C")]
	[Token(Token = "0x6000899")]
	private void OnColumnResized(Column column) { }

	[Address(RVA = "0x1C47F7C", Offset = "0x1C47F7C", Length = "0x1F0")]
	[Token(Token = "0x6000897")]
	private void OnColumnsPropertyChanged(object sender, BindablePropertyChangedEventArgs args) { }

	[Address(RVA = "0x1C478C0", Offset = "0x1C478C0", Length = "0x264")]
	[Token(Token = "0x6000896")]
	public override bool Remove(Column column) { }

	[Address(RVA = "0x1C46D30", Offset = "0x1C46D30", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000881")]
	internal void remove_changed(Action<ColumnsDataType> value) { }

	[Address(RVA = "0x1C46E8C", Offset = "0x1C46E8C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000885")]
	internal void remove_columnAdded(Action<Column, Int32> value) { }

	[Address(RVA = "0x1C4709C", Offset = "0x1C4709C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000889")]
	internal void remove_columnChanged(Action<Column, ColumnDataType> value) { }

	[Address(RVA = "0x1C46F3C", Offset = "0x1C46F3C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000887")]
	internal void remove_columnRemoved(Action<Column> value) { }

	[Address(RVA = "0x1C472AC", Offset = "0x1C472AC", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600088D")]
	internal void remove_columnReordered(Action<Column, Int32, Int32> value) { }

	[Address(RVA = "0x1C471FC", Offset = "0x1C471FC", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600088B")]
	internal void remove_columnResized(Action<Column> value) { }

	[Address(RVA = "0x1C465F4", Offset = "0x1C465F4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000875")]
	public override void remove_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	[Address(RVA = "0x1C48610", Offset = "0x1C48610", Length = "0x108")]
	[Token(Token = "0x60008A0")]
	public void ReorderDisplay(int from, int to) { }

	[Address(RVA = "0x1C466AC", Offset = "0x1C466AC", Length = "0xA4")]
	[Token(Token = "0x6000877")]
	public void set_primaryColumnName(string value) { }

	[Address(RVA = "0x1C46800", Offset = "0x1C46800", Length = "0xA4")]
	[Token(Token = "0x6000879")]
	public void set_reorderable(bool value) { }

	[Address(RVA = "0x1C468AC", Offset = "0x1C468AC", Length = "0xA4")]
	[Token(Token = "0x600087B")]
	public void set_resizable(bool value) { }

	[Address(RVA = "0x1C46958", Offset = "0x1C46958", Length = "0xA4")]
	[Token(Token = "0x600087D")]
	public void set_resizePreview(bool value) { }

	[Address(RVA = "0x1C46DE8", Offset = "0x1C46DE8", Length = "0xA4")]
	[Token(Token = "0x6000883")]
	public void set_stretchMode(StretchMode value) { }

	[Address(RVA = "0x1C473C4", Offset = "0x1C473C4", Length = "0x4")]
	[Token(Token = "0x6000890")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x1C46A74", Offset = "0x1C46A74", Length = "0x20C")]
	[Token(Token = "0x60008A3")]
	private void UpdateVisibleColumns() { }

}

