namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x2000040")]
public struct DataSourceContext
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000140")]
	private readonly object <dataSource>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000141")]
	private readonly PropertyPath <dataSourcePath>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x1700003D")]
	public object dataSource
	{
		[Address(RVA = "0x1B36FC4", Offset = "0x1B36FC4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60001F9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003E")]
	public PropertyPath dataSourcePath
	{
		[Address(RVA = "0x1B36FCC", Offset = "0x1B36FCC", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x60001FA")]
		 get { } //Length: 16
	}

	[Address(RVA = "0x1B36FDC", Offset = "0x1B36FDC", Length = "0x10")]
	[Token(Token = "0x60001FB")]
	public DataSourceContext(object dataSource, in PropertyPath dataSourcePath) { }

	[Address(RVA = "0x1B36FC4", Offset = "0x1B36FC4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60001F9")]
	public object get_dataSource() { }

	[Address(RVA = "0x1B36FCC", Offset = "0x1B36FCC", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x60001FA")]
	public PropertyPath get_dataSourcePath() { }

}

