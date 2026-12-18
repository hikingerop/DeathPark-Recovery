namespace UnityEngine.UIElements;

[Token(Token = "0x200002C")]
[UxmlObject]
public class DataBinding : Binding, IDataSourceProvider
{
	[Token(Token = "0x40000F1")]
	private static MethodInfo s_UpdateUIMethodInfo; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000F2")]
	private BindingMode m_BindingMode; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000F3")]
	private ConverterGroup m_SourceToUiConverters; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000F4")]
	private ConverterGroup m_UiToSourceConverters; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000F5")]
	private object <dataSource>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000F6")]
	private Type <dataSourceType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40000F7")]
	private PropertyPath <dataSourcePath>k__BackingField; //Field offset: 0x48

	[CreateProperty]
	[Token(Token = "0x1700002F")]
	public BindingMode bindingMode
	{
		[Address(RVA = "0x1B30A24", Offset = "0x1B30A24", Length = "0x8")]
		[Token(Token = "0x6000178")]
		 get { } //Length: 8
		[Address(RVA = "0x1B30A2C", Offset = "0x1B30A2C", Length = "0x1C")]
		[Token(Token = "0x6000179")]
		 set { } //Length: 28
	}

	[CreateProperty]
	[Token(Token = "0x1700002C")]
	public override object dataSource
	{
		[Address(RVA = "0x1B309E8", Offset = "0x1B309E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000172")]
		 get { } //Length: 8
		[Address(RVA = "0x1B309F0", Offset = "0x1B309F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000173")]
		 set { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x1700002E")]
	public override PropertyPath dataSourcePath
	{
		[Address(RVA = "0x1B30A08", Offset = "0x1B30A08", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x6000176")]
		 get { } //Length: 16
		[Address(RVA = "0x1B30A18", Offset = "0x1B30A18", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000177")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700002D")]
	public Type dataSourceType
	{
		[Address(RVA = "0x1B309F8", Offset = "0x1B309F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000174")]
		 get { } //Length: 8
		[Address(RVA = "0x1B30A00", Offset = "0x1B30A00", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000175")]
		 set { } //Length: 8
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x17000030")]
	public ConverterGroup sourceToUiConverters
	{
		[Address(RVA = "0x1B30A48", Offset = "0x1B30A48", Length = "0x80")]
		[Token(Token = "0x600017A")]
		 get { } //Length: 128
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x17000031")]
	public ConverterGroup uiToSourceConverters
	{
		[Address(RVA = "0x1B30AC8", Offset = "0x1B30AC8", Length = "0x80")]
		[Token(Token = "0x600017B")]
		 get { } //Length: 128
	}

	[Token(Token = "0x1700002B")]
	internal static MethodInfo updateUIMethod
	{
		[Address(RVA = "0x1B243C4", Offset = "0x1B243C4", Length = "0x5C")]
		[Token(Token = "0x6000170")]
		internal get { } //Length: 92
	}

	[Address(RVA = "0x1B30B48", Offset = "0x1B30B48", Length = "0x8C")]
	[Token(Token = "0x600017C")]
	public void ApplyConverterGroupToSource(ConverterGroup group) { }

	[Address(RVA = "0x1B30BD4", Offset = "0x1B30BD4", Length = "0x8C")]
	[Token(Token = "0x600017D")]
	public void ApplyConverterGroupToUI(ConverterGroup group) { }

	[Address(RVA = "0x1B3085C", Offset = "0x1B3085C", Length = "0x18C")]
	[Token(Token = "0x6000171")]
	private static MethodInfo CacheReflectionInfo() { }

	[Address(RVA = "0x1B30A24", Offset = "0x1B30A24", Length = "0x8")]
	[Token(Token = "0x6000178")]
	public BindingMode get_bindingMode() { }

	[Address(RVA = "0x1B309E8", Offset = "0x1B309E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000172")]
	public override object get_dataSource() { }

	[Address(RVA = "0x1B30A08", Offset = "0x1B30A08", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x6000176")]
	public override PropertyPath get_dataSourcePath() { }

	[Address(RVA = "0x1B309F8", Offset = "0x1B309F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000174")]
	public Type get_dataSourceType() { }

	[Address(RVA = "0x1B30A48", Offset = "0x1B30A48", Length = "0x80")]
	[Token(Token = "0x600017A")]
	public ConverterGroup get_sourceToUiConverters() { }

	[Address(RVA = "0x1B30AC8", Offset = "0x1B30AC8", Length = "0x80")]
	[Token(Token = "0x600017B")]
	public ConverterGroup get_uiToSourceConverters() { }

	[Address(RVA = "0x1B243C4", Offset = "0x1B243C4", Length = "0x5C")]
	[Token(Token = "0x6000170")]
	internal static MethodInfo get_updateUIMethod() { }

	[Address(RVA = "0xF0D458", Offset = "0xF0D458", Length = "0x7CC")]
	[Token(Token = "0x6000180")]
	internal static string GetSetValueErrorString(VisitReturnCode returnCode, object source, in PropertyPath sourcePath, object target, in BindingId targetPath, TValue extractedValueFromSource) { }

	[Address(RVA = "0x1B30A2C", Offset = "0x1B30A2C", Length = "0x1C")]
	[Token(Token = "0x6000179")]
	public void set_bindingMode(BindingMode value) { }

	[Address(RVA = "0x1B309F0", Offset = "0x1B309F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000173")]
	public void set_dataSource(object value) { }

	[Address(RVA = "0x1B30A18", Offset = "0x1B30A18", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000177")]
	public void set_dataSourcePath(PropertyPath value) { }

	[Address(RVA = "0x1B30A00", Offset = "0x1B30A00", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000175")]
	public void set_dataSourceType(Type value) { }

	[Address(RVA = "0xF0DC24", Offset = "0xF0DC24", Length = "0x288")]
	[Token(Token = "0x600017F")]
	protected private override BindingResult UpdateSource(in BindingContext context, ref TValue value) { }

	[Address(RVA = "0xF0DEAC", Offset = "0xF0DEAC", Length = "0x448")]
	[Token(Token = "0x600017E")]
	protected private override BindingResult UpdateUI(in BindingContext context, ref TValue value) { }

}

