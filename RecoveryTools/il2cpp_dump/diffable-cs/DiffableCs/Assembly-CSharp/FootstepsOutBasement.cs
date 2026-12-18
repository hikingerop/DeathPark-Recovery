//Type is in global namespace

[Token(Token = "0x2000030")]
public class FootstepsOutBasement : BasementController
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000127")]
	private GameObject _playerSound; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000128")]
	private GameObject _enemySound; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000129")]
	public BasementController basementController; //Field offset: 0x30

	[Address(RVA = "0xE1449C", Offset = "0xE1449C", Length = "0x8")]
	[Token(Token = "0x60000BE")]
	public FootstepsOutBasement() { }

	[Address(RVA = "0xE142C4", Offset = "0xE142C4", Length = "0x1D8")]
	[Token(Token = "0x60000BD")]
	private void OnTriggerEnter(Collider collider) { }

}

