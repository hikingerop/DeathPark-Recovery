namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002AF")]
public class DebugUIHandlerIndirectFloatField : DebugUIHandlerWidget
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C46")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C47")]
	public Text valueLabel; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000C48")]
	public Func<Single> getter; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000C49")]
	public Action<Single> setter; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000C4A")]
	public Func<Single> incStepGetter; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000C4B")]
	public Func<Single> incStepMultGetter; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000C4C")]
	public Func<Single> decimalsGetter; //Field offset: 0x90

	[Address(RVA = "0x1992800", Offset = "0x1992800", Length = "0x1C")]
	[Token(Token = "0x6001289")]
	public DebugUIHandlerIndirectFloatField() { }

	[Address(RVA = "0x1992720", Offset = "0x1992720", Length = "0xD8")]
	[Token(Token = "0x6001287")]
	private void ChangeValue(bool fast, float multiplier) { }

	[Address(RVA = "0x1990550", Offset = "0x1990550", Length = "0x4")]
	[Token(Token = "0x6001282")]
	public void Init() { }

	[Address(RVA = "0x19927F8", Offset = "0x19927F8", Length = "0x8")]
	[Token(Token = "0x6001286")]
	public virtual void OnDecrement(bool fast) { }

	[Address(RVA = "0x19926C8", Offset = "0x19926C8", Length = "0x50")]
	[Token(Token = "0x6001284")]
	public virtual void OnDeselection() { }

	[Address(RVA = "0x1992718", Offset = "0x1992718", Length = "0x8")]
	[Token(Token = "0x6001285")]
	public virtual void OnIncrement(bool fast) { }

	[Address(RVA = "0x1992670", Offset = "0x1992670", Length = "0x58")]
	[Token(Token = "0x6001283")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x199255C", Offset = "0x199255C", Length = "0x114")]
	[Token(Token = "0x6001288")]
	private void UpdateValueLabel() { }

}

