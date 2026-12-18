namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002BC")]
public class DebugUIHandlerRow : DebugUIHandlerFoldout
{
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C79")]
	private float m_Timer; //Field offset: 0x80

	[Address(RVA = "0x1995264", Offset = "0x1995264", Length = "0x1C")]
	[Token(Token = "0x60012D8")]
	public DebugUIHandlerRow() { }

	[Address(RVA = "0x1994BB8", Offset = "0x1994BB8", Length = "0x130")]
	[Token(Token = "0x60012D4")]
	private GameObject GetChild(int index) { }

	[Address(RVA = "0x1994D68", Offset = "0x1994D68", Length = "0x134")]
	[Token(Token = "0x60012D6")]
	private bool IsActive(Table table, int index, GameObject child) { }

	[Address(RVA = "0x1994BB0", Offset = "0x1994BB0", Length = "0x8")]
	[Token(Token = "0x60012D3")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1994CE8", Offset = "0x1994CE8", Length = "0x80")]
	[Token(Token = "0x60012D5")]
	private bool TryGetChild(int index, out GameObject child) { }

	[Address(RVA = "0x1994E9C", Offset = "0x1994E9C", Length = "0x3C8")]
	[Token(Token = "0x60012D7")]
	protected void Update() { }

}

