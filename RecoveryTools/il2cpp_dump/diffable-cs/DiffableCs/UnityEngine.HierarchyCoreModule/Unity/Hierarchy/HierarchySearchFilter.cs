namespace Unity.Hierarchy;

[NativeHeader("Modules/HierarchyCore/Public/HierarchySearch.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000025")]
public struct HierarchySearchFilter
{
	[Token(Token = "0x4000064")]
	private static readonly Char[] s_WhiteSpaces; //Field offset: 0x0
	[Token(Token = "0x4000065")]
	private static readonly HierarchySearchFilter s_Invalid; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000066")]
	private string <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000067")]
	private string <Value>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000068")]
	private float <NumValue>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000069")]
	private HierarchySearchFilterOperator <Op>k__BackingField; //Field offset: 0x14

	[IsReadOnly]
	[Token(Token = "0x17000021")]
	public static HierarchySearchFilter Invalid
	{
		[Address(RVA = "0x1A77B10", Offset = "0x1A77B10", Length = "0x58")]
		[Token(Token = "0x60000CC")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000022")]
	public bool IsValid
	{
		[Address(RVA = "0x1A77B68", Offset = "0x1A77B68", Length = "0x64")]
		[Token(Token = "0x60000CD")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000023")]
	public string Name
	{
		[Address(RVA = "0x1A77BCC", Offset = "0x1A77BCC", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60000CE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000025")]
	public float NumValue
	{
		[Address(RVA = "0x1A77BDC", Offset = "0x1A77BDC", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60000D0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000026")]
	public HierarchySearchFilterOperator Op
	{
		[Address(RVA = "0x1A77BE4", Offset = "0x1A77BE4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60000D1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000024")]
	public string Value
	{
		[Address(RVA = "0x1A77BD4", Offset = "0x1A77BD4", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x60000CF")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A77EBC", Offset = "0x1A77EBC", Length = "0x94")]
	[Token(Token = "0x60000D5")]
	private static HierarchySearchFilter() { }

	[Address(RVA = "0x1A77B10", Offset = "0x1A77B10", Length = "0x58")]
	[Token(Token = "0x60000CC")]
	public static HierarchySearchFilter get_Invalid() { }

	[Address(RVA = "0x1A77B68", Offset = "0x1A77B68", Length = "0x64")]
	[Token(Token = "0x60000CD")]
	public bool get_IsValid() { }

	[Address(RVA = "0x1A77BCC", Offset = "0x1A77BCC", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60000CE")]
	public string get_Name() { }

	[Address(RVA = "0x1A77BDC", Offset = "0x1A77BDC", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60000D0")]
	public float get_NumValue() { }

	[Address(RVA = "0x1A77BE4", Offset = "0x1A77BE4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60000D1")]
	public HierarchySearchFilterOperator get_Op() { }

	[Address(RVA = "0x1A77BD4", Offset = "0x1A77BD4", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x60000CF")]
	public string get_Value() { }

	[Address(RVA = "0x1A77DE8", Offset = "0x1A77DE8", Length = "0xD4")]
	[Token(Token = "0x60000D4")]
	internal static string QuoteStringIfNeeded(string s) { }

	[Address(RVA = "0x1A77BEC", Offset = "0x1A77BEC", Length = "0x114")]
	[Token(Token = "0x60000D2")]
	public static string ToString(HierarchySearchFilterOperator op) { }

	[Address(RVA = "0x1A77D00", Offset = "0x1A77D00", Length = "0xE8")]
	[Token(Token = "0x60000D3")]
	public virtual string ToString() { }

}

