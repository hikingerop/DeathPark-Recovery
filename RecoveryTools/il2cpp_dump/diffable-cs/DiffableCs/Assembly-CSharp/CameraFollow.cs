//Type is in global namespace

[Token(Token = "0x2000016")]
public class CameraFollow : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000067")]
	public Transform head; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000068")]
	public Transform cameraPoint; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000069")]
	public Transform player; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400006A")]
	public Vector3 headPosition; //Field offset: 0x38
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400006B")]
	public Vector3 delta; //Field offset: 0x44

	[Address(RVA = "0xE10C70", Offset = "0xE10C70", Length = "0x8")]
	[Token(Token = "0x6000064")]
	public CameraFollow() { }

	[Address(RVA = "0xE10BA8", Offset = "0xE10BA8", Length = "0xC8")]
	[Token(Token = "0x6000063")]
	private void Update() { }

}

