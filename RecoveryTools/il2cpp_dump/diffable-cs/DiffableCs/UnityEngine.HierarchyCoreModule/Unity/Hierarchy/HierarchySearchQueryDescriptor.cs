namespace Unity.Hierarchy;

[NativeAsStruct]
[NativeHeader("Modules/HierarchyCore/Public/HierarchySearch.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000026")]
public sealed class HierarchySearchQueryDescriptor
{
	[CompilerGenerated]
	[Token(Token = "0x2000027")]
	private sealed class <>c
	{
		[Token(Token = "0x4000072")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000073")]
		public static Func<HierarchySearchFilter, Boolean> <>9__33_0; //Field offset: 0x8
		[Token(Token = "0x4000074")]
		public static Func<HierarchySearchFilter, Boolean> <>9__33_1; //Field offset: 0x10

		[Address(RVA = "0x1A78784", Offset = "0x1A78784", Length = "0x5C")]
		[Token(Token = "0x60000E6")]
		private static <>c() { }

		[Address(RVA = "0x1A787E0", Offset = "0x1A787E0", Length = "0x8")]
		[Token(Token = "0x60000E7")]
		public <>c() { }

		[Address(RVA = "0x1A787E8", Offset = "0x1A787E8", Length = "0xB8")]
		[Token(Token = "0x60000E8")]
		internal bool <.ctor>b__33_0(HierarchySearchFilter f) { }

		[Address(RVA = "0x1A788A0", Offset = "0x1A788A0", Length = "0xAC")]
		[Token(Token = "0x60000E9")]
		internal bool <.ctor>b__33_1(HierarchySearchFilter f) { }

	}

	[Token(Token = "0x400006A")]
	private static readonly HashSet<String> s_SystemFilters; //Field offset: 0x0
	[Token(Token = "0x400006B")]
	private static readonly HierarchySearchQueryDescriptor s_Empty; //Field offset: 0x8
	[Token(Token = "0x400006C")]
	private static readonly HierarchySearchQueryDescriptor s_InvalidQuery; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400006D")]
	private HierarchySearchFilter[] <SystemFilters>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400006E")]
	private HierarchySearchFilter[] <Filters>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400006F")]
	private String[] <TextValues>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000070")]
	private bool <Strict>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000071")]
	private bool <Invalid>k__BackingField; //Field offset: 0x29

	[Token(Token = "0x17000028")]
	public HierarchySearchFilter[] Filters
	{
		[Address(RVA = "0x1A77F60", Offset = "0x1A77F60", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D8")]
		 get { } //Length: 8
		[Address(RVA = "0x1A77F68", Offset = "0x1A77F68", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002B")]
	public bool Invalid
	{
		[Address(RVA = "0x1A77F88", Offset = "0x1A77F88", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700002A")]
	public bool Strict
	{
		[Address(RVA = "0x1A77F80", Offset = "0x1A77F80", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DC")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000027")]
	public HierarchySearchFilter[] SystemFilters
	{
		[Address(RVA = "0x1A77F50", Offset = "0x1A77F50", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D6")]
		 get { } //Length: 8
		[Address(RVA = "0x1A77F58", Offset = "0x1A77F58", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000D7")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000029")]
	public String[] TextValues
	{
		[Address(RVA = "0x1A77F70", Offset = "0x1A77F70", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DA")]
		 get { } //Length: 8
		[Address(RVA = "0x1A77F78", Offset = "0x1A77F78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000DB")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A78634", Offset = "0x1A78634", Length = "0x150")]
	[Token(Token = "0x60000E5")]
	private static HierarchySearchQueryDescriptor() { }

	[Address(RVA = "0x1A77F90", Offset = "0x1A77F90", Length = "0x388")]
	[Token(Token = "0x60000DE")]
	public HierarchySearchQueryDescriptor(HierarchySearchFilter[] filters = null, String[] textValues = null) { }

	[Address(RVA = "0x1A78454", Offset = "0x1A78454", Length = "0x68")]
	[Token(Token = "0x60000E0")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.HierarchyModule"})]
	internal string BuildFilterQuery() { }

	[Address(RVA = "0x1A7831C", Offset = "0x1A7831C", Length = "0x138")]
	[Token(Token = "0x60000E3")]
	internal string BuildQuery() { }

	[Address(RVA = "0x1A784BC", Offset = "0x1A784BC", Length = "0x68")]
	[Token(Token = "0x60000E1")]
	internal string BuildSystemFilterQuery() { }

	[Address(RVA = "0x1A78524", Offset = "0x1A78524", Length = "0x110")]
	[Token(Token = "0x60000E2")]
	internal string BuildTextQuery() { }

	[Address(RVA = "0x1A77F60", Offset = "0x1A77F60", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D8")]
	public HierarchySearchFilter[] get_Filters() { }

	[Address(RVA = "0x1A77F50", Offset = "0x1A77F50", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D6")]
	public HierarchySearchFilter[] get_SystemFilters() { }

	[Address(RVA = "0x1A77F70", Offset = "0x1A77F70", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DA")]
	public String[] get_TextValues() { }

	[Address(RVA = "0x1A77F68", Offset = "0x1A77F68", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D9")]
	public void set_Filters(HierarchySearchFilter[] value) { }

	[Address(RVA = "0x1A77F88", Offset = "0x1A77F88", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DD")]
	public void set_Invalid(bool value) { }

	[Address(RVA = "0x1A77F80", Offset = "0x1A77F80", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DC")]
	public void set_Strict(bool value) { }

	[Address(RVA = "0x1A77F58", Offset = "0x1A77F58", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000D7")]
	public void set_SystemFilters(HierarchySearchFilter[] value) { }

	[Address(RVA = "0x1A77F78", Offset = "0x1A77F78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000DB")]
	public void set_TextValues(String[] value) { }

	[Address(RVA = "0x1A78318", Offset = "0x1A78318", Length = "0x4")]
	[Token(Token = "0x60000DF")]
	public virtual string ToString() { }

	[Address(RVA = "0xF29B7C", Offset = "0xF29B7C", Length = "0x7D8")]
	[Token(Token = "0x60000E4")]
	private static T[] Where(IEnumerable<T> src, Func<T, Boolean> pred) { }

}

