//Type is in global namespace

[Token(Token = "0x2000019")]
public class CastingToObjects : MonoBehaviour
{
	[Token(Token = "0x4000078")]
	public static string selectedObject; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000079")]
	public string internalObject; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400007A")]
	public RaycastHit theObject; //Field offset: 0x28

	[Address(RVA = "0xE111B4", Offset = "0xE111B4", Length = "0x8")]
	[Token(Token = "0x6000071")]
	public CastingToObjects() { }

	[Address(RVA = "0xE1102C", Offset = "0xE1102C", Length = "0x188")]
	[Token(Token = "0x6000070")]
	private void Update() { }

}

