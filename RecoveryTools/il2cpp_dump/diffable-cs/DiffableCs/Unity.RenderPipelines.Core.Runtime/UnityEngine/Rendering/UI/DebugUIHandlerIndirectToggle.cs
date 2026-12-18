namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002B0")]
public class DebugUIHandlerIndirectToggle : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C4D")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C4E")]
	public Toggle valueToggle; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C4F")]
	public Image checkmarkImage; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C50")]
	public Func<Int32, Boolean> getter; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C51")]
	public Action<Int32, Boolean> setter; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000C52")]
	internal int index; //Field offset: 0x88

	[Address(RVA = "0x1992984", Offset = "0x1992984", Length = "0x1C")]
	[Token(Token = "0x6001290")]
	public DebugUIHandlerIndirectToggle() { }

	[Address(RVA = "0x198D090", Offset = "0x198D090", Length = "0xAC")]
	[Token(Token = "0x600128A")]
	public void Init() { }

	[Address(RVA = "0x1992904", Offset = "0x1992904", Length = "0x80")]
	[Token(Token = "0x600128E")]
	public virtual void OnAction() { }

	[Address(RVA = "0x19928B4", Offset = "0x19928B4", Length = "0x50")]
	[Token(Token = "0x600128D")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x199285C", Offset = "0x199285C", Length = "0x58")]
	[Token(Token = "0x600128C")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x199281C", Offset = "0x199281C", Length = "0x40")]
	[Token(Token = "0x600128B")]
	private void OnToggleValueChanged(bool value) { }

	[Address(RVA = "0x198D51C", Offset = "0x198D51C", Length = "0xBC")]
	[Token(Token = "0x600128F")]
	internal void UpdateValueLabel() { }

}

