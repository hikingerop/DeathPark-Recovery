namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000087")]
public sealed class WingedEdgeEnumerator : IEnumerator<WingedEdge>, IEnumerator, IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000282")]
	private WingedEdge m_Start; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000283")]
	private WingedEdge m_Current; //Field offset: 0x18

	[Token(Token = "0x170000BE")]
	public override WingedEdge Current
	{
		[Address(RVA = "0x183CCB8", Offset = "0x183CCB8", Length = "0x8")]
		[Token(Token = "0x600046C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000BF")]
	private override object System.Collections.IEnumerator.Current
	{
		[Address(RVA = "0x183CCC0", Offset = "0x183CCC0", Length = "0x8")]
		[Token(Token = "0x600046D")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x183CC4C", Offset = "0x183CC4C", Length = "0x28")]
	[Token(Token = "0x6000469")]
	public WingedEdgeEnumerator(WingedEdge start) { }

	[Address(RVA = "0x183CCC8", Offset = "0x183CCC8", Length = "0x4")]
	[Token(Token = "0x600046E")]
	public override void Dispose() { }

	[Address(RVA = "0x183CCB8", Offset = "0x183CCB8", Length = "0x8")]
	[Token(Token = "0x600046C")]
	public override WingedEdge get_Current() { }

	[Address(RVA = "0x183CC74", Offset = "0x183CC74", Length = "0x3C")]
	[Token(Token = "0x600046A")]
	public override bool MoveNext() { }

	[Address(RVA = "0x183CCB0", Offset = "0x183CCB0", Length = "0x8")]
	[Token(Token = "0x600046B")]
	public override void Reset() { }

	[Address(RVA = "0x183CCC0", Offset = "0x183CCC0", Length = "0x8")]
	[Token(Token = "0x600046D")]
	private override object System.Collections.IEnumerator.get_Current() { }

}

