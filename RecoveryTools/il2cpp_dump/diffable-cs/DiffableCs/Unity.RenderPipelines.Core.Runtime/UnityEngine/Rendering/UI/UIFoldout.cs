namespace UnityEngine.Rendering.UI;

[ExecuteAlways]
[Token(Token = "0x20002C8")]
public class UIFoldout : Toggle
{
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x4000CAE")]
	public GameObject content; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x4000CAF")]
	public GameObject arrowOpened; //Field offset: 0x130
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x4000CB0")]
	public GameObject arrowClosed; //Field offset: 0x138

	[Address(RVA = "0x1998838", Offset = "0x1998838", Length = "0x19C")]
	[Token(Token = "0x6001354")]
	public UIFoldout() { }

	[Address(RVA = "0x199863C", Offset = "0x199863C", Length = "0xC")]
	[Token(Token = "0x6001351")]
	private void OnValidate() { }

	[Address(RVA = "0x1998634", Offset = "0x1998634", Length = "0x8")]
	[Token(Token = "0x6001352")]
	public void SetState(bool state) { }

	[Address(RVA = "0x1998648", Offset = "0x1998648", Length = "0x1F0")]
	[Token(Token = "0x6001353")]
	public void SetState(bool state, bool rebuildLayout) { }

	[Address(RVA = "0x1998574", Offset = "0x1998574", Length = "0xC0")]
	[Token(Token = "0x6001350")]
	protected virtual void Start() { }

}

