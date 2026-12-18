namespace Unity.Properties;

[Token(Token = "0x2000057")]
public abstract class PathVisitor : IPropertyBagVisitor, IPropertyVisitor
{
	[IsReadOnly]
	[Token(Token = "0x2000058")]
	private struct PropertyScope : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007E")]
		private readonly PathVisitor m_Visitor; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400007F")]
		private readonly IProperty m_Property; //Field offset: 0x8

		[Address(RVA = "0x1AB0910", Offset = "0x1AB0910", Length = "0x20")]
		[Token(Token = "0x6000149")]
		public PropertyScope(PathVisitor visitor, IProperty property) { }

		[Address(RVA = "0x1AB0930", Offset = "0x1AB0930", Length = "0x1C")]
		[Token(Token = "0x600014A")]
		public override void Dispose() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000079")]
	private int m_PathIndex; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400007A")]
	private PropertyPath <Path>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400007B")]
	private IProperty <Property>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x400007C")]
	private bool <ReadonlyVisit>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x400007D")]
	private VisitReturnCode <ReturnCode>k__BackingField; //Field offset: 0xB4

	[Token(Token = "0x1700003B")]
	public PropertyPath Path
	{
		[Address(RVA = "0x1AB08C4", Offset = "0x1AB08C4", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x600013C")]
		 get { } //Length: 16
		[Address(RVA = "0x1AB08D4", Offset = "0x1AB08D4", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x600013D")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700003C")]
	private IProperty Property
	{
		[Address(RVA = "0x1AB08E0", Offset = "0x1AB08E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600013F")]
		private get { } //Length: 8
		[Address(RVA = "0x1AB08E8", Offset = "0x1AB08E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000140")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700003D")]
	public bool ReadonlyVisit
	{
		[Address(RVA = "0x1AB08F0", Offset = "0x1AB08F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000141")]
		 get { } //Length: 8
		[Address(RVA = "0x1AB08F8", Offset = "0x1AB08F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000142")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700003E")]
	public VisitReturnCode ReturnCode
	{
		[Address(RVA = "0x1AB0900", Offset = "0x1AB0900", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000143")]
		 get { } //Length: 8
		[Address(RVA = "0x1AB0908", Offset = "0x1AB0908", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000144")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1AACD68", Offset = "0x1AACD68", Length = "0x8")]
	[Token(Token = "0x6000148")]
	protected PathVisitor() { }

	[Address(RVA = "0x1AB08C4", Offset = "0x1AB08C4", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x600013C")]
	public PropertyPath get_Path() { }

	[Address(RVA = "0x1AB08E0", Offset = "0x1AB08E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600013F")]
	private IProperty get_Property() { }

	[Address(RVA = "0x1AB08F0", Offset = "0x1AB08F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000141")]
	public bool get_ReadonlyVisit() { }

	[Address(RVA = "0x1AB0900", Offset = "0x1AB0900", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000143")]
	public VisitReturnCode get_ReturnCode() { }

	[Address(RVA = "0x1AACD34", Offset = "0x1AACD34", Length = "0x2C")]
	[Token(Token = "0x600013E")]
	public override void Reset() { }

	[Address(RVA = "0x1AB08D4", Offset = "0x1AB08D4", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x600013D")]
	public void set_Path(PropertyPath value) { }

	[Address(RVA = "0x1AB08E8", Offset = "0x1AB08E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000140")]
	private void set_Property(IProperty value) { }

	[Address(RVA = "0x1AB08F8", Offset = "0x1AB08F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000142")]
	public void set_ReadonlyVisit(bool value) { }

	[Address(RVA = "0x1AB0908", Offset = "0x1AB0908", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000144")]
	protected void set_ReturnCode(VisitReturnCode value) { }

	[Address(RVA = "0xF43374", Offset = "0xF43374", Length = "0xB74")]
	[Token(Token = "0x6000145")]
	private override void Unity.Properties.IPropertyBagVisitor.Visit(IPropertyBag<TContainer> properties, ref TContainer container) { }

	[Address(RVA = "0xF43EE8", Offset = "0xF43EE8", Length = "0x3AC")]
	[Token(Token = "0x6000146")]
	private override void Unity.Properties.IPropertyVisitor.Visit(Property<TContainer, TValue> property, ref TContainer container) { }

	[Address(RVA = "0xF44294", Offset = "0xF44294", Length = "0x4")]
	[Token(Token = "0x6000147")]
	protected override void VisitPath(Property<TContainer, TValue> property, ref TContainer container, ref TValue value) { }

}

