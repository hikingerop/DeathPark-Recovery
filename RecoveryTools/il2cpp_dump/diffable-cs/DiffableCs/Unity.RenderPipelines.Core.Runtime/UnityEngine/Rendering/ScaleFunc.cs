namespace UnityEngine.Rendering;

[Token(Token = "0x2000195")]
public sealed class ScaleFunc : MulticastDelegate
{

	[Address(RVA = "0x193C7F0", Offset = "0x193C7F0", Length = "0x8C")]
	[Token(Token = "0x6000B56")]
	public ScaleFunc(object object, IntPtr method) { }

	[Address(RVA = "0x193C890", Offset = "0x193C890", Length = "0x84")]
	[Token(Token = "0x6000B58")]
	public override IAsyncResult BeginInvoke(Vector2Int size, AsyncCallback callback, object object) { }

	[Address(RVA = "0x193C914", Offset = "0x193C914", Length = "0x28")]
	[Token(Token = "0x6000B59")]
	public override Vector2Int EndInvoke(IAsyncResult result) { }

	[Address(RVA = "0x193C87C", Offset = "0x193C87C", Length = "0x14")]
	[Token(Token = "0x6000B57")]
	public override Vector2Int Invoke(Vector2Int size) { }

}

