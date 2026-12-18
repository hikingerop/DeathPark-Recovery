namespace UnityEngine;

[Token(Token = "0x2000026")]
internal sealed class GUIScrollGroup : GUILayoutGroup
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40000F1")]
	public float calcMinWidth; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x40000F2")]
	public float calcMaxWidth; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40000F3")]
	public float calcMinHeight; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x40000F4")]
	public float calcMaxHeight; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40000F5")]
	public float clientWidth; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x40000F6")]
	public float clientHeight; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40000F7")]
	public bool allowHorizontalScroll; //Field offset: 0xA8
	[FieldOffset(Offset = "0xA9")]
	[Token(Token = "0x40000F8")]
	public bool allowVerticalScroll; //Field offset: 0xA9
	[FieldOffset(Offset = "0xAA")]
	[Token(Token = "0x40000F9")]
	public bool needsHorizontalScrollbar; //Field offset: 0xAA
	[FieldOffset(Offset = "0xAB")]
	[Token(Token = "0x40000FA")]
	public bool needsVerticalScrollbar; //Field offset: 0xAB
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40000FB")]
	public GUIStyle horizontalScrollbar; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40000FC")]
	public GUIStyle verticalScrollbar; //Field offset: 0xB8

	[Address(RVA = "0x1A913F4", Offset = "0x1A913F4", Length = "0x5C")]
	[RequiredByNativeCode]
	[Token(Token = "0x600020D")]
	public GUIScrollGroup() { }

	[Address(RVA = "0x1A9159C", Offset = "0x1A9159C", Length = "0xD0")]
	[Token(Token = "0x6000210")]
	public virtual void CalcHeight() { }

	[Address(RVA = "0x1A91450", Offset = "0x1A91450", Length = "0x74")]
	[Token(Token = "0x600020E")]
	public virtual void CalcWidth() { }

	[Address(RVA = "0x1A914C4", Offset = "0x1A914C4", Length = "0xD8")]
	[Token(Token = "0x600020F")]
	public virtual void SetHorizontal(float x, float width) { }

	[Address(RVA = "0x1A9166C", Offset = "0x1A9166C", Length = "0x164")]
	[Token(Token = "0x6000211")]
	public virtual void SetVertical(float y, float height) { }

}

