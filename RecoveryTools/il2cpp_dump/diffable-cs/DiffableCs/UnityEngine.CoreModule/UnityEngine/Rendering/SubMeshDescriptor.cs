namespace UnityEngine.Rendering;

[Token(Token = "0x20002DA")]
public struct SubMeshDescriptor
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400080D")]
	private Bounds <bounds>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400080E")]
	private MeshTopology <topology>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400080F")]
	private int <indexStart>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000810")]
	private int <indexCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000811")]
	private int <baseVertex>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000812")]
	private int <firstVertex>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000813")]
	private int <vertexCount>k__BackingField; //Field offset: 0x2C

	[Token(Token = "0x17000271")]
	public int baseVertex
	{
		[Address(RVA = "0x1A4D3D0", Offset = "0x1A4D3D0", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000ED4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700026D")]
	public Bounds bounds
	{
		[Address(RVA = "0x1A4D3A4", Offset = "0x1A4D3A4", Length = "0x14")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000ED0")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000272")]
	public int firstVertex
	{
		[Address(RVA = "0x1A4D3D8", Offset = "0x1A4D3D8", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000ED5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000270")]
	public int indexCount
	{
		[Address(RVA = "0x1A4D3C8", Offset = "0x1A4D3C8", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000ED3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700026F")]
	public int indexStart
	{
		[Address(RVA = "0x1A4D3C0", Offset = "0x1A4D3C0", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000ED2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700026E")]
	public MeshTopology topology
	{
		[Address(RVA = "0x1A4D3B8", Offset = "0x1A4D3B8", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000ED1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000273")]
	public int vertexCount
	{
		[Address(RVA = "0x1A4D3E0", Offset = "0x1A4D3E0", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000ED6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A4D3D0", Offset = "0x1A4D3D0", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000ED4")]
	public int get_baseVertex() { }

	[Address(RVA = "0x1A4D3A4", Offset = "0x1A4D3A4", Length = "0x14")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000ED0")]
	public Bounds get_bounds() { }

	[Address(RVA = "0x1A4D3D8", Offset = "0x1A4D3D8", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000ED5")]
	public int get_firstVertex() { }

	[Address(RVA = "0x1A4D3C8", Offset = "0x1A4D3C8", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000ED3")]
	public int get_indexCount() { }

	[Address(RVA = "0x1A4D3C0", Offset = "0x1A4D3C0", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000ED2")]
	public int get_indexStart() { }

	[Address(RVA = "0x1A4D3B8", Offset = "0x1A4D3B8", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000ED1")]
	public MeshTopology get_topology() { }

	[Address(RVA = "0x1A4D3E0", Offset = "0x1A4D3E0", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000ED6")]
	public int get_vertexCount() { }

	[Address(RVA = "0x1A4D3E8", Offset = "0x1A4D3E8", Length = "0x290")]
	[Token(Token = "0x6000ED7")]
	public virtual string ToString() { }

}

