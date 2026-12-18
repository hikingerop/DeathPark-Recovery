namespace UnityEngine.UIElements;

[Token(Token = "0x200011D")]
[UxmlObject]
public class SortColumnDescription : INotifyBindablePropertyChanged
{
	[Obsolete("UxmlObjectFactory<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200011F")]
	public class UxmlObjectFactory : UxmlObjectFactory<SortColumnDescription>
	{

		[Address(RVA = "0x1C4E30C", Offset = "0x1C4E30C", Length = "0x48")]
		[Token(Token = "0x600090D")]
		public UxmlObjectFactory() { }

	}

	[Obsolete("UxmlObjectFactory<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200011E")]
	public class UxmlObjectFactory : UxmlObjectFactory<T, UxmlObjectTraits`1<T>>
	{

		[Address(RVA = "0x10826B8", Offset = "0x10826B8", Length = "0x1C")]
		[Token(Token = "0x600090C")]
		public UxmlObjectFactory`1() { }

	}

	[Obsolete("UxmlObjectTraits<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000120")]
	public class UxmlObjectTraits : UxmlObjectTraits<T>
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005AD")]
		private readonly UxmlStringAttributeDescription m_ColumnName; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005AE")]
		private readonly UxmlIntAttributeDescription m_ColumnIndex; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005AF")]
		private readonly UxmlEnumAttributeDescription<SortDirection> m_SortDescription; //Field offset: 0x0

		[Address(RVA = "0x1083FDC", Offset = "0x1083FDC", Length = "0x190")]
		[Token(Token = "0x600090F")]
		public UxmlObjectTraits`1() { }

		[Address(RVA = "0x1083E94", Offset = "0x1083E94", Length = "0x148")]
		[Token(Token = "0x600090E")]
		public virtual void Init(ref T obj, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40005A4")]
	private static readonly BindingId columnNameProperty; //Field offset: 0x0
	[Token(Token = "0x40005A5")]
	private static readonly BindingId columnIndexProperty; //Field offset: 0x98
	[Token(Token = "0x40005A6")]
	private static readonly BindingId directionProperty; //Field offset: 0x130
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x40005A7")]
	private int m_ColumnIndex; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x40005A8")]
	private string m_ColumnName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40005A9")]
	private SortDirection m_SortDirection; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005AA")]
	private EventHandler<BindablePropertyChangedEventArgs> propertyChanged; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005AB")]
	private Column <column>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005AC")]
	private Action<SortColumnDescription> changed; //Field offset: 0x38

	[Token(Token = "0x14000022")]
	internal event Action<SortColumnDescription> changed
	{
		[Address(RVA = "0x1C4DFF4", Offset = "0x1C4DFF4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000905")]
		internal add { } //Length: 176
		[Address(RVA = "0x1C4E0A4", Offset = "0x1C4E0A4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000906")]
		internal remove { } //Length: 176
	}

	[Token(Token = "0x14000021")]
	public override event EventHandler<BindablePropertyChangedEventArgs> propertyChanged
	{
		[Address(RVA = "0x1C4DC18", Offset = "0x1C4DC18", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60008FB")]
		 add { } //Length: 176
		[Address(RVA = "0x1C4DCC8", Offset = "0x1C4DCC8", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60008FC")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x17000185")]
	public internal Column column
	{
		[Address(RVA = "0x1C4DF40", Offset = "0x1C4DF40", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000901")]
		 get { } //Length: 8
		[Address(RVA = "0x1C4DF48", Offset = "0x1C4DF48", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000902")]
		internal set { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x17000184")]
	public int columnIndex
	{
		[Address(RVA = "0x1C4DE9C", Offset = "0x1C4DE9C", Length = "0x8")]
		[Token(Token = "0x60008FF")]
		 get { } //Length: 8
		[Address(RVA = "0x1C4DEA4", Offset = "0x1C4DEA4", Length = "0x9C")]
		[Token(Token = "0x6000900")]
		 set { } //Length: 156
	}

	[CreateProperty]
	[Token(Token = "0x17000183")]
	public string columnName
	{
		[Address(RVA = "0x1C4DD78", Offset = "0x1C4DD78", Length = "0x8")]
		[Token(Token = "0x60008FD")]
		 get { } //Length: 8
		[Address(RVA = "0x1C4DD80", Offset = "0x1C4DD80", Length = "0xA0")]
		[Token(Token = "0x60008FE")]
		 set { } //Length: 160
	}

	[CreateProperty]
	[Token(Token = "0x17000186")]
	public SortDirection direction
	{
		[Address(RVA = "0x1C4DF50", Offset = "0x1C4DF50", Length = "0x8")]
		[Token(Token = "0x6000903")]
		 get { } //Length: 8
		[Address(RVA = "0x1C4DF58", Offset = "0x1C4DF58", Length = "0x9C")]
		[Token(Token = "0x6000904")]
		 set { } //Length: 156
	}

	[Address(RVA = "0x1C4E1EC", Offset = "0x1C4E1EC", Length = "0x120")]
	[Token(Token = "0x600090B")]
	private static SortColumnDescription() { }

	[Address(RVA = "0x1C4E1A8", Offset = "0x1C4E1A8", Length = "0x44")]
	[Token(Token = "0x6000909")]
	public SortColumnDescription(string columnName, SortDirection direction) { }

	[Address(RVA = "0x1C4E164", Offset = "0x1C4E164", Length = "0x44")]
	[Token(Token = "0x6000908")]
	public SortColumnDescription(int columnIndex, SortDirection direction) { }

	[Address(RVA = "0x1C4E154", Offset = "0x1C4E154", Length = "0x10")]
	[Token(Token = "0x6000907")]
	public SortColumnDescription() { }

	[Address(RVA = "0x1C4DFF4", Offset = "0x1C4DFF4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000905")]
	internal void add_changed(Action<SortColumnDescription> value) { }

	[Address(RVA = "0x1C4DC18", Offset = "0x1C4DC18", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60008FB")]
	public override void add_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	[Address(RVA = "0x1C4DF40", Offset = "0x1C4DF40", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000901")]
	public Column get_column() { }

	[Address(RVA = "0x1C4DE9C", Offset = "0x1C4DE9C", Length = "0x8")]
	[Token(Token = "0x60008FF")]
	public int get_columnIndex() { }

	[Address(RVA = "0x1C4DD78", Offset = "0x1C4DD78", Length = "0x8")]
	[Token(Token = "0x60008FD")]
	public string get_columnName() { }

	[Address(RVA = "0x1C4DF50", Offset = "0x1C4DF50", Length = "0x8")]
	[Token(Token = "0x6000903")]
	public SortDirection get_direction() { }

	[Address(RVA = "0x1C4DE20", Offset = "0x1C4DE20", Length = "0x7C")]
	[Token(Token = "0x600090A")]
	private void NotifyPropertyChanged(in BindingId property) { }

	[Address(RVA = "0x1C4E0A4", Offset = "0x1C4E0A4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000906")]
	internal void remove_changed(Action<SortColumnDescription> value) { }

	[Address(RVA = "0x1C4DCC8", Offset = "0x1C4DCC8", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60008FC")]
	public override void remove_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	[Address(RVA = "0x1C4DF48", Offset = "0x1C4DF48", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000902")]
	internal void set_column(Column value) { }

	[Address(RVA = "0x1C4DEA4", Offset = "0x1C4DEA4", Length = "0x9C")]
	[Token(Token = "0x6000900")]
	public void set_columnIndex(int value) { }

	[Address(RVA = "0x1C4DD80", Offset = "0x1C4DD80", Length = "0xA0")]
	[Token(Token = "0x60008FE")]
	public void set_columnName(string value) { }

	[Address(RVA = "0x1C4DF58", Offset = "0x1C4DF58", Length = "0x9C")]
	[Token(Token = "0x6000904")]
	public void set_direction(SortDirection value) { }

}

