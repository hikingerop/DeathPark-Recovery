namespace UnityEngine.Rendering;

[Token(Token = "0x2000327")]
public struct RenderQueueRange : IEquatable<RenderQueueRange>
{
	[Token(Token = "0x4000994")]
	public static readonly int minimumBound; //Field offset: 0x0
	[Token(Token = "0x4000995")]
	public static readonly int maximumBound; //Field offset: 0x4
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000992")]
	private int m_LowerBound; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000993")]
	private int m_UpperBound; //Field offset: 0x4

	[Token(Token = "0x170002C1")]
	public static RenderQueueRange all
	{
		[Address(RVA = "0x1A6426C", Offset = "0x1A6426C", Length = "0x8")]
		[Token(Token = "0x60011D8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002C2")]
	public int lowerBound
	{
		[Address(RVA = "0x1A66024", Offset = "0x1A66024", Length = "0x8")]
		[Token(Token = "0x60011D9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002C3")]
	public int upperBound
	{
		[Address(RVA = "0x1A6602C", Offset = "0x1A6602C", Length = "0x8")]
		[Token(Token = "0x60011DA")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A660EC", Offset = "0x1A660EC", Length = "0x50")]
	[Token(Token = "0x60011DE")]
	private static RenderQueueRange() { }

	[Address(RVA = "0x1A64364", Offset = "0x1A64364", Length = "0x28")]
	[Token(Token = "0x60011DB")]
	public override bool Equals(RenderQueueRange other) { }

	[Address(RVA = "0x1A66034", Offset = "0x1A66034", Length = "0xB8")]
	[Token(Token = "0x60011DC")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A6426C", Offset = "0x1A6426C", Length = "0x8")]
	[Token(Token = "0x60011D8")]
	public static RenderQueueRange get_all() { }

	[Address(RVA = "0x1A66024", Offset = "0x1A66024", Length = "0x8")]
	[Token(Token = "0x60011D9")]
	public int get_lowerBound() { }

	[Address(RVA = "0x1A6602C", Offset = "0x1A6602C", Length = "0x8")]
	[Token(Token = "0x60011DA")]
	public int get_upperBound() { }

	[Address(RVA = "0x1A644A8", Offset = "0x1A644A8", Length = "0x14")]
	[Token(Token = "0x60011DD")]
	public virtual int GetHashCode() { }

}

