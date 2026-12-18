namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002A5")]
public class DebugUIHandlerContainer : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20002A6")]
	private sealed class <>c__DisplayClass3_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C2D")]
		public DebugUIHandlerWidget widget; //Field offset: 0x10

		[Address(RVA = "0x1990D7C", Offset = "0x1990D7C", Length = "0x8")]
		[Token(Token = "0x6001252")]
		public <>c__DisplayClass3_0() { }

		[Address(RVA = "0x1990D8C", Offset = "0x1990D8C", Length = "0x6C")]
		[Token(Token = "0x6001253")]
		internal bool <IsDirectChild>b__0(DebugUIHandlerWidget x) { }

	}

	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000C2C")]
	public RectTransform contentHolder; //Field offset: 0x20

	[Address(RVA = "0x1990D84", Offset = "0x1990D84", Length = "0x8")]
	[Token(Token = "0x6001251")]
	public DebugUIHandlerContainer() { }

	[Address(RVA = "0x19909D0", Offset = "0x19909D0", Length = "0x3AC")]
	[Token(Token = "0x6001250")]
	private List<DebugUIHandlerWidget> GetActiveChildren() { }

	[Address(RVA = "0x198DAA4", Offset = "0x198DAA4", Length = "0x94")]
	[Token(Token = "0x600124D")]
	internal DebugUIHandlerWidget GetFirstItem() { }

	[Address(RVA = "0x198D7BC", Offset = "0x198D7BC", Length = "0x94")]
	[Token(Token = "0x600124E")]
	internal DebugUIHandlerWidget GetLastItem() { }

	[Address(RVA = "0x198D6BC", Offset = "0x198D6BC", Length = "0x100")]
	[Token(Token = "0x600124F")]
	internal bool IsDirectChild(DebugUIHandlerWidget widget) { }

}

