//Type is in global namespace

[Token(Token = "0x20000B7")]
public class FireworkItem : MonoBehaviour, IInteractiveItem, IInteractable
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000314")]
	public FireworkType type; //Field offset: 0x20

	[Address(RVA = "0xE2DD5C", Offset = "0xE2DD5C", Length = "0x8")]
	[Token(Token = "0x6000365")]
	public FireworkItem() { }

	[Address(RVA = "0xE2DADC", Offset = "0xE2DADC", Length = "0x280")]
	[Token(Token = "0x6000364")]
	public override void Operate() { }

	[Address(RVA = "0xE2D9F0", Offset = "0xE2D9F0", Length = "0xEC")]
	[Token(Token = "0x6000363")]
	private void Start() { }

}

