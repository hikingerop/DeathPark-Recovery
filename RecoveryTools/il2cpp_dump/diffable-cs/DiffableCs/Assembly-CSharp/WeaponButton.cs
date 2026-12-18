//Type is in global namespace

[Token(Token = "0x2000195")]
public class WeaponButton : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006A4")]
	private Button _button; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006A5")]
	public WeaponType weaponType; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40006A6")]
	public Text shellsCount; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40006A7")]
	public bool isMeleeWeapon; //Field offset: 0x38

	[Address(RVA = "0xE57770", Offset = "0xE57770", Length = "0x8")]
	[Token(Token = "0x60007D6")]
	public WeaponButton() { }

	[Address(RVA = "0xE5744C", Offset = "0xE5744C", Length = "0x2DC")]
	[Token(Token = "0x60007D4")]
	private void OnButtonClick() { }

	[Address(RVA = "0xE57728", Offset = "0xE57728", Length = "0x48")]
	[Token(Token = "0x60007D5")]
	public void SetShellsCount(int count) { }

	[Address(RVA = "0xE57388", Offset = "0xE57388", Length = "0xC4")]
	[Token(Token = "0x60007D3")]
	private void Start() { }

}

