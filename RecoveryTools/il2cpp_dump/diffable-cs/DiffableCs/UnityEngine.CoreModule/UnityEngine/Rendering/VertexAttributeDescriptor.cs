namespace UnityEngine.Rendering;

[Token(Token = "0x20002DB")]
[UsedByNativeCode]
public struct VertexAttributeDescriptor : IEquatable<VertexAttributeDescriptor>
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000814")]
	private VertexAttribute <attribute>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000815")]
	private VertexAttributeFormat <format>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000816")]
	private int <dimension>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000817")]
	private int <stream>k__BackingField; //Field offset: 0xC

	[Token(Token = "0x17000274")]
	public VertexAttribute attribute
	{
		[Address(RVA = "0x1A4D678", Offset = "0x1A4D678", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000ED8")]
		 get { } //Length: 8
		[Address(RVA = "0x1A4D680", Offset = "0x1A4D680", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000ED9")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000276")]
	public int dimension
	{
		[Address(RVA = "0x1A4D698", Offset = "0x1A4D698", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000EDC")]
		 get { } //Length: 8
		[Address(RVA = "0x1A4D6A0", Offset = "0x1A4D6A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EDD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000275")]
	public VertexAttributeFormat format
	{
		[Address(RVA = "0x1A4D688", Offset = "0x1A4D688", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000EDA")]
		 get { } //Length: 8
		[Address(RVA = "0x1A4D690", Offset = "0x1A4D690", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EDB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000277")]
	public int stream
	{
		[Address(RVA = "0x1A4D6A8", Offset = "0x1A4D6A8", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000EDE")]
		 get { } //Length: 8
		[Address(RVA = "0x1A4D6B0", Offset = "0x1A4D6B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EDF")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A4D6B8", Offset = "0x1A4D6B8", Length = "0xC")]
	[Token(Token = "0x6000EE0")]
	public VertexAttributeDescriptor(VertexAttribute attribute = 0, VertexAttributeFormat format = 0, int dimension = 3, int stream = 0) { }

	[Address(RVA = "0x1A4D8B0", Offset = "0x1A4D8B0", Length = "0xA8")]
	[Token(Token = "0x6000EE3")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x1A4D958", Offset = "0x1A4D958", Length = "0x44")]
	[Token(Token = "0x6000EE4")]
	public override bool Equals(VertexAttributeDescriptor other) { }

	[Address(RVA = "0x1A4D678", Offset = "0x1A4D678", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000ED8")]
	public VertexAttribute get_attribute() { }

	[Address(RVA = "0x1A4D698", Offset = "0x1A4D698", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000EDC")]
	public int get_dimension() { }

	[Address(RVA = "0x1A4D688", Offset = "0x1A4D688", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000EDA")]
	public VertexAttributeFormat get_format() { }

	[Address(RVA = "0x1A4D6A8", Offset = "0x1A4D6A8", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000EDE")]
	public int get_stream() { }

	[Address(RVA = "0x1A4D88C", Offset = "0x1A4D88C", Length = "0x24")]
	[Token(Token = "0x6000EE2")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A4D680", Offset = "0x1A4D680", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000ED9")]
	public void set_attribute(VertexAttribute value) { }

	[Address(RVA = "0x1A4D6A0", Offset = "0x1A4D6A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EDD")]
	public void set_dimension(int value) { }

	[Address(RVA = "0x1A4D690", Offset = "0x1A4D690", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EDB")]
	public void set_format(VertexAttributeFormat value) { }

	[Address(RVA = "0x1A4D6B0", Offset = "0x1A4D6B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EDF")]
	public void set_stream(int value) { }

	[Address(RVA = "0x1A4D6C4", Offset = "0x1A4D6C4", Length = "0x1C8")]
	[Token(Token = "0x6000EE1")]
	public virtual string ToString() { }

}

