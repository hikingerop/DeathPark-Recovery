namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002A0")]
public class DebugUIPrefabBundle
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C15")]
	public string type; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C16")]
	public RectTransform prefab; //Field offset: 0x18

	[Address(RVA = "0x198DCA0", Offset = "0x198DCA0", Length = "0x8")]
	[Token(Token = "0x600121E")]
	public DebugUIPrefabBundle() { }

}

