//Type is in global namespace

[Token(Token = "0x200002F")]
public class FootstepsInBasement : BasementController
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000124")]
	private GameObject _playerSound; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000125")]
	private GameObject _enemySound; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000126")]
	public BasementController basementController; //Field offset: 0x30

	[Address(RVA = "0xE142BC", Offset = "0xE142BC", Length = "0x8")]
	[Token(Token = "0x60000BC")]
	public FootstepsInBasement() { }

	[Address(RVA = "0xE140D4", Offset = "0xE140D4", Length = "0x1E8")]
	[Token(Token = "0x60000BB")]
	private void OnTriggerEnter(Collider collider) { }

}

