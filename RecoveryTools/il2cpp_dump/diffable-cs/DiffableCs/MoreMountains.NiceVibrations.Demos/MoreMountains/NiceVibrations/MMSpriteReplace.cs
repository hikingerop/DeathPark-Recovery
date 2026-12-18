namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000025")]
public class MMSpriteReplace : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Header("Sprites")]
	[Token(Token = "0x400011A")]
	public Sprite OnSprite; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400011B")]
	public Sprite OffSprite; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Header("Start settings")]
	[Token(Token = "0x400011C")]
	public bool StartsOn; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400011D")]
	protected Image _image; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400011E")]
	protected SpriteRenderer _spriteRenderer; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400011F")]
	protected MMTouchButton _mmTouchButton; //Field offset: 0x48

	[Token(Token = "0x1700000F")]
	public bool CurrentValue
	{
		[Address(RVA = "0x1120410", Offset = "0x1120410", Length = "0x70")]
		[Token(Token = "0x60000B2")]
		 get { } //Length: 112
	}

	[Address(RVA = "0x1120B24", Offset = "0x1120B24", Length = "0x10")]
	[Token(Token = "0x60000BA")]
	public MMSpriteReplace() { }

	[Address(RVA = "0x1120410", Offset = "0x1120410", Length = "0x70")]
	[Token(Token = "0x60000B2")]
	public bool get_CurrentValue() { }

	[Address(RVA = "0x112048C", Offset = "0x112048C", Length = "0x1FC")]
	[Token(Token = "0x60000B4")]
	protected override void Initialization() { }

	[Address(RVA = "0x11208CC", Offset = "0x11208CC", Length = "0xC4")]
	[Token(Token = "0x60000B7")]
	protected override void SpriteOff() { }

	[Address(RVA = "0x1120A60", Offset = "0x1120A60", Length = "0xC4")]
	[Token(Token = "0x60000B9")]
	protected override void SpriteOn() { }

	[Address(RVA = "0x1120480", Offset = "0x1120480", Length = "0xC")]
	[Token(Token = "0x60000B3")]
	protected override void Start() { }

	[Address(RVA = "0x1120688", Offset = "0x1120688", Length = "0x174")]
	[Token(Token = "0x60000B5")]
	public override void Swap() { }

	[Address(RVA = "0x11207FC", Offset = "0x11207FC", Length = "0xD0")]
	[Token(Token = "0x60000B6")]
	public override void SwitchToOffSprite() { }

	[Address(RVA = "0x1120990", Offset = "0x1120990", Length = "0xD0")]
	[Token(Token = "0x60000B8")]
	public override void SwitchToOnSprite() { }

}

