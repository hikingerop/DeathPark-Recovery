namespace Unity.Properties;

[DefaultMember("Item")]
[IsReadOnly]
[Token(Token = "0x200001B")]
public struct PropertyPath : IEquatable<PropertyPath>
{
	[CompilerGenerated]
	[Token(Token = "0x200001C")]
	private struct <>c__DisplayClass36_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000033")]
		public int index; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000034")]
		public int length; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000035")]
		public string path; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000036")]
		public int state; //Field offset: 0x10

	}

	[Token(Token = "0x400002C")]
	internal const int k_InlineCount = 4; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400002D")]
	private readonly PropertyPathPart m_Part0; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400002E")]
	private readonly PropertyPathPart m_Part1; //Field offset: 0x20
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400002F")]
	private readonly PropertyPathPart m_Part2; //Field offset: 0x40
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000030")]
	private readonly PropertyPathPart m_Part3; //Field offset: 0x60
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000031")]
	private readonly PropertyPathPart[] m_AdditionalParts; //Field offset: 0x80
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000032")]
	private readonly int <Length>k__BackingField; //Field offset: 0x88

	[Token(Token = "0x17000013")]
	public bool IsEmpty
	{
		[Address(RVA = "0x1AADA0C", Offset = "0x1AADA0C", Length = "0x10")]
		[Token(Token = "0x6000050")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000014")]
	public PropertyPathPart Item
	{
		[Address(RVA = "0x1AADA1C", Offset = "0x1AADA1C", Length = "0xF4")]
		[Token(Token = "0x6000051")]
		 get { } //Length: 244
	}

	[Token(Token = "0x17000012")]
	public int Length
	{
		[Address(RVA = "0x1AADA04", Offset = "0x1AADA04", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600004F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1AADB10", Offset = "0x1AADB10", Length = "0x6C")]
	[Token(Token = "0x6000052")]
	public PropertyPath(string path) { }

	[Address(RVA = "0x1AAEB84", Offset = "0x1AAEB84", Length = "0x28")]
	[Token(Token = "0x6000053")]
	private PropertyPath(in PropertyPathPart part) { }

	[Address(RVA = "0x1AAEBAC", Offset = "0x1AAEBAC", Length = "0x2C")]
	[Token(Token = "0x6000054")]
	private PropertyPath(in PropertyPathPart part0, in PropertyPathPart part1) { }

	[Address(RVA = "0x1AAEBD8", Offset = "0x1AAEBD8", Length = "0x30")]
	[Token(Token = "0x6000055")]
	private PropertyPath(in PropertyPathPart part0, in PropertyPathPart part1, in PropertyPathPart part2) { }

	[Address(RVA = "0x1AAEC08", Offset = "0x1AAEC08", Length = "0x30")]
	[Token(Token = "0x6000056")]
	private PropertyPath(in PropertyPathPart part0, in PropertyPathPart part1, in PropertyPathPart part2, in PropertyPathPart part3) { }

	[Address(RVA = "0x1AAEC38", Offset = "0x1AAEC38", Length = "0x1E8")]
	[Token(Token = "0x6000057")]
	internal PropertyPath(List<PropertyPathPart> parts) { }

	[Address(RVA = "0x1AB003C", Offset = "0x1AB003C", Length = "0x140")]
	[CompilerGenerated]
	[Token(Token = "0x6000069")]
	internal static void <ConstructFromPath>g__ReadNext|36_1(ref <>c__DisplayClass36_0 unnamed_param_0) { }

	[Address(RVA = "0x1AAFFEC", Offset = "0x1AAFFEC", Length = "0x50")]
	[CompilerGenerated]
	[Token(Token = "0x6000068")]
	internal static void <ConstructFromPath>g__TrimStart|36_0(ref <>c__DisplayClass36_0 unnamed_param_0) { }

	[Address(RVA = "0x1AAF5E4", Offset = "0x1AAF5E4", Length = "0x68")]
	[Token(Token = "0x600005B")]
	public static PropertyPath AppendIndex(in PropertyPath path, int index) { }

	[Address(RVA = "0x1AAF2CC", Offset = "0x1AAF2CC", Length = "0x318")]
	[Token(Token = "0x600005A")]
	public static PropertyPath AppendPart(in PropertyPath path, in PropertyPathPart part) { }

	[Address(RVA = "0x1AAF64C", Offset = "0x1AAF64C", Length = "0x2B4")]
	[Token(Token = "0x600005C")]
	public static PropertyPath AppendProperty(in PropertyPath path, IProperty property) { }

	[Address(RVA = "0x1AAFF38", Offset = "0x1AAFF38", Length = "0xB4")]
	[Token(Token = "0x6000060")]
	private static void AppendToBuilder(in PropertyPathPart part, StringBuilder builder) { }

	[Address(RVA = "0x1AAEE9C", Offset = "0x1AAEE9C", Length = "0x390")]
	[Token(Token = "0x6000059")]
	public static PropertyPath Combine(in PropertyPath path, in PropertyPath pathToAppend) { }

	[Address(RVA = "0x1AADB7C", Offset = "0x1AADB7C", Length = "0x1008")]
	[Token(Token = "0x6000062")]
	private static PropertyPath ConstructFromPath(string path) { }

	[Address(RVA = "0x1AB01B0", Offset = "0x1AB01B0", Length = "0x9C")]
	[Token(Token = "0x6000065")]
	public override bool Equals(PropertyPath other) { }

	[Address(RVA = "0x1AB02A0", Offset = "0x1AB02A0", Length = "0x90")]
	[Token(Token = "0x6000066")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1AAEE20", Offset = "0x1AAEE20", Length = "0x7C")]
	[Token(Token = "0x6000058")]
	public static PropertyPath FromIndex(int index) { }

	[Address(RVA = "0x1AADA0C", Offset = "0x1AADA0C", Length = "0x10")]
	[Token(Token = "0x6000050")]
	public bool get_IsEmpty() { }

	[Address(RVA = "0x1AADA1C", Offset = "0x1AADA1C", Length = "0xF4")]
	[Token(Token = "0x6000051")]
	public PropertyPathPart get_Item(int index) { }

	[Address(RVA = "0x1AADA04", Offset = "0x1AADA04", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600004F")]
	public int get_Length() { }

	[Address(RVA = "0x1AB0330", Offset = "0x1AB0330", Length = "0xF8")]
	[Token(Token = "0x6000067")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1AAF22C", Offset = "0x1AAF22C", Length = "0xA0")]
	[Token(Token = "0x6000061")]
	private static void GetParts(in PropertyPath path, List<PropertyPathPart> parts) { }

	[Address(RVA = "0x1AB017C", Offset = "0x1AB017C", Length = "0x34")]
	[Token(Token = "0x6000063")]
	public static bool op_Equality(PropertyPath lhs, PropertyPath rhs) { }

	[Address(RVA = "0x1AB024C", Offset = "0x1AB024C", Length = "0x54")]
	[Token(Token = "0x6000064")]
	public static bool op_Inequality(PropertyPath lhs, PropertyPath rhs) { }

	[Address(RVA = "0x1AAF900", Offset = "0x1AAF900", Length = "0x3C")]
	[Token(Token = "0x600005D")]
	public static PropertyPath Pop(in PropertyPath path) { }

	[Address(RVA = "0x1AAF93C", Offset = "0x1AAF93C", Length = "0x470")]
	[Token(Token = "0x600005E")]
	public static PropertyPath SubPath(in PropertyPath path, int startIndex, int length) { }

	[Address(RVA = "0x1AAFDAC", Offset = "0x1AAFDAC", Length = "0x18C")]
	[Token(Token = "0x600005F")]
	public virtual string ToString() { }

}

