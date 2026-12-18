//Type is in global namespace

[Token(Token = "0x200018B")]
public class Life : Perk
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000675")]
	private Text _text; //Field offset: 0x38

	[Address(RVA = "0xE55330", Offset = "0xE55330", Length = "0x8")]
	[Token(Token = "0x6000797")]
	public Life() { }

	[Address(RVA = "0xE54F14", Offset = "0xE54F14", Length = "0x68")]
	[Token(Token = "0x6000794")]
	public virtual void Awake() { }

	[Address(RVA = "0xE55210", Offset = "0xE55210", Length = "0x120")]
	[Token(Token = "0x6000796")]
	public virtual void SetActivePerk(float visibleAlpha) { }

	[Address(RVA = "0xE54FDC", Offset = "0xE54FDC", Length = "0xA4")]
	[Token(Token = "0x6000795")]
	public virtual void SetVisible(float alpha) { }

}

