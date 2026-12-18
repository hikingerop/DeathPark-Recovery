//Type is in global namespace

[Token(Token = "0x20000B8")]
public class Gold : MonoBehaviour, IInteractiveItem, IInteractable
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000315")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000316")]
	public int amount; //Field offset: 0x24

	[Address(RVA = "0xE2E438", Offset = "0xE2E438", Length = "0x8")]
	[Token(Token = "0x600036C")]
	public Gold() { }

	[Address(RVA = "0xE2E290", Offset = "0xE2E290", Length = "0x1A8")]
	[Token(Token = "0x600036B")]
	private void ActivatedGoldsChanged() { }

	[Address(RVA = "0xE2DE50", Offset = "0xE2DE50", Length = "0xC")]
	[Token(Token = "0x6000367")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE2DF40", Offset = "0xE2DF40", Length = "0xEC")]
	[Token(Token = "0x6000369")]
	private void OnDisable() { }

	[Address(RVA = "0xE2DE5C", Offset = "0xE2DE5C", Length = "0xE4")]
	[Token(Token = "0x6000368")]
	private void OnEnable() { }

	[Address(RVA = "0xE2E02C", Offset = "0xE2E02C", Length = "0x264")]
	[Token(Token = "0x600036A")]
	public override void Operate() { }

	[Address(RVA = "0xE2DD64", Offset = "0xE2DD64", Length = "0xEC")]
	[Token(Token = "0x6000366")]
	private void Start() { }

}

