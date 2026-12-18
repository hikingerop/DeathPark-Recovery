//Type is in global namespace

[Token(Token = "0x200001B")]
public class CopyTransform : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400007C")]
	public Transform copy; //Field offset: 0x20

	[Address(RVA = "0xE112E0", Offset = "0xE112E0", Length = "0x8")]
	[Token(Token = "0x6000076")]
	public CopyTransform() { }

	[Address(RVA = "0xE11264", Offset = "0xE11264", Length = "0x7C")]
	[Token(Token = "0x6000075")]
	private void Update() { }

}

