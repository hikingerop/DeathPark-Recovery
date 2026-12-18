namespace MoreMountains.NiceVibrations;

[RequireComponent(typeof(Text))]
[Token(Token = "0x200002F")]
public class VersionNumber : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000177")]
	public string Version; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000178")]
	protected Text _text; //Field offset: 0x28

	[Address(RVA = "0x112363C", Offset = "0x112363C", Length = "0x50")]
	[Token(Token = "0x60000FB")]
	public VersionNumber() { }

	[Address(RVA = "0x112340C", Offset = "0x112340C", Length = "0x68")]
	[Token(Token = "0x60000F9")]
	protected override void Awake() { }

	[Address(RVA = "0x1123474", Offset = "0x1123474", Length = "0x1C8")]
	[Token(Token = "0x60000FA")]
	protected override void Start() { }

}

