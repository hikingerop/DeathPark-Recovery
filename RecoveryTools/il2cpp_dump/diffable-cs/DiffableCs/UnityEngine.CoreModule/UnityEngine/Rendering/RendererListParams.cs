namespace UnityEngine.Rendering;

[Token(Token = "0x200032D")]
public struct RendererListParams : IEquatable<RendererListParams>
{
	[Token(Token = "0x40009B6")]
	public static readonly RendererListParams Invalid; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009B7")]
	public CullingResults cullingResults; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40009B8")]
	public DrawingSettings drawSettings; //Field offset: 0x10
	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x40009B9")]
	public FilteringSettings filteringSettings; //Field offset: 0xD4
	[FieldOffset(Offset = "0xF4")]
	[Token(Token = "0x40009BA")]
	public ShaderTagId tagName; //Field offset: 0xF4
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40009BB")]
	public bool isPassTagName; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40009BC")]
	public Nullable<NativeArray`1<ShaderTagId>> tagValues; //Field offset: 0x100
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x40009BD")]
	public Nullable<NativeArray`1<RenderStateBlock>> stateBlocks; //Field offset: 0x118

	[Token(Token = "0x170002C5")]
	internal int numStateBlocks
	{
		[Address(RVA = "0x1A66650", Offset = "0x1A66650", Length = "0xAC")]
		[Token(Token = "0x60011E8")]
		internal get { } //Length: 172
	}

	[Token(Token = "0x170002C6")]
	internal IntPtr stateBlocksPtr
	{
		[Address(RVA = "0x1A666FC", Offset = "0x1A666FC", Length = "0xD0")]
		[Token(Token = "0x60011E9")]
		internal get { } //Length: 208
	}

	[Token(Token = "0x170002C7")]
	internal IntPtr tagsValuePtr
	{
		[Address(RVA = "0x1A667CC", Offset = "0x1A667CC", Length = "0xD0")]
		[Token(Token = "0x60011EA")]
		internal get { } //Length: 208
	}

	[Address(RVA = "0x1A67384", Offset = "0x1A67384", Length = "0x4C")]
	[Token(Token = "0x60011EF")]
	private static RendererListParams() { }

	[Address(RVA = "0x1A66DE4", Offset = "0x1A66DE4", Length = "0x354")]
	[Token(Token = "0x60011EC")]
	public override bool Equals(RendererListParams other) { }

	[Address(RVA = "0x1A67144", Offset = "0x1A67144", Length = "0xFC")]
	[Token(Token = "0x60011ED")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A66650", Offset = "0x1A66650", Length = "0xAC")]
	[Token(Token = "0x60011E8")]
	internal int get_numStateBlocks() { }

	[Address(RVA = "0x1A666FC", Offset = "0x1A666FC", Length = "0xD0")]
	[Token(Token = "0x60011E9")]
	internal IntPtr get_stateBlocksPtr() { }

	[Address(RVA = "0x1A667CC", Offset = "0x1A667CC", Length = "0xD0")]
	[Token(Token = "0x60011EA")]
	internal IntPtr get_tagsValuePtr() { }

	[Address(RVA = "0x1A67240", Offset = "0x1A67240", Length = "0x124")]
	[Token(Token = "0x60011EE")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A6689C", Offset = "0x1A6689C", Length = "0x548")]
	[Token(Token = "0x60011EB")]
	internal void Validate() { }

}

