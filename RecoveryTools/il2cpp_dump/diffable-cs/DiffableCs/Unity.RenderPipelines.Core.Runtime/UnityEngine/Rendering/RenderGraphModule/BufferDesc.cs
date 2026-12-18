namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x200025B")]
public struct BufferDesc
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A81")]
	public int count; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000A82")]
	public int stride; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000A83")]
	public string name; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A84")]
	public Target target; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000A85")]
	public UsageFlags usageFlags; //Field offset: 0x14

	[Address(RVA = "0x1971FE8", Offset = "0x1971FE8", Length = "0x20")]
	[Token(Token = "0x6001082")]
	public BufferDesc(int count, int stride) { }

	[Address(RVA = "0x1972008", Offset = "0x1972008", Length = "0x14")]
	[Token(Token = "0x6001083")]
	public BufferDesc(int count, int stride, Target target) { }

	[Address(RVA = "0x197201C", Offset = "0x197201C", Length = "0x48")]
	[Token(Token = "0x6001084")]
	public virtual int GetHashCode() { }

}

