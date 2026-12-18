//Type is in global namespace

[Token(Token = "0x200015D")]
public class EnemyCheckbox : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005CB")]
	private Toggle _checkbox; //Field offset: 0x20

	[Address(RVA = "0xE48D9C", Offset = "0xE48D9C", Length = "0x8")]
	[Token(Token = "0x600069E")]
	public EnemyCheckbox() { }

	[Address(RVA = "0xE48C30", Offset = "0xE48C30", Length = "0x16C")]
	[Token(Token = "0x600069D")]
	private void OnValueChanged(bool value) { }

	[Address(RVA = "0xE48B58", Offset = "0xE48B58", Length = "0xD8")]
	[Token(Token = "0x600069C")]
	private void Start() { }

}

