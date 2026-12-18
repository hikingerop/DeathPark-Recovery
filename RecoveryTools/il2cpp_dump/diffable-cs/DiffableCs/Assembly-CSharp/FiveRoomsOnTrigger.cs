//Type is in global namespace

[Token(Token = "0x200002D")]
public class FiveRoomsOnTrigger : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000122")]
	public GameObject fiveRooms; //Field offset: 0x20

	[Address(RVA = "0xE13ED4", Offset = "0xE13ED4", Length = "0x8")]
	[Token(Token = "0x60000B7")]
	public FiveRoomsOnTrigger() { }

	[Address(RVA = "0xE13E58", Offset = "0xE13E58", Length = "0x7C")]
	[Token(Token = "0x60000B6")]
	private void OnTriggerEnter(Collider collider) { }

}

