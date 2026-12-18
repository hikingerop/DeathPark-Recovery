namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200001C")]
public class MMFPSUnlock : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000C9")]
	public int TargetFPS; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Range(0, 2)]
	[Token(Token = "0x40000CA")]
	public int VSyncCount; //Field offset: 0x24

	[Address(RVA = "0x111ECC0", Offset = "0x111ECC0", Length = "0x8")]
	[Token(Token = "0x6000092")]
	public MMFPSUnlock() { }

	[Address(RVA = "0x111EC4C", Offset = "0x111EC4C", Length = "0xC")]
	[Token(Token = "0x6000090")]
	protected override void OnValidate() { }

	[Address(RVA = "0x111EC40", Offset = "0x111EC40", Length = "0xC")]
	[Token(Token = "0x600008F")]
	protected override void Start() { }

	[Address(RVA = "0x111EC58", Offset = "0x111EC58", Length = "0x68")]
	[Token(Token = "0x6000091")]
	protected override void UpdateSettings() { }

}

