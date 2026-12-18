//Type is in global namespace

[Token(Token = "0x2000045")]
public class FirstAppearance : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000185")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x4000186")]
	private bool _isSkip; //Field offset: 0x21
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000187")]
	public Transform startPoint; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000188")]
	public Transform endPoint; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000189")]
	public PlayableDirector director; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400018A")]
	public Button skip; //Field offset: 0x40

	[Address(RVA = "0xE1A350", Offset = "0xE1A350", Length = "0x8")]
	[Token(Token = "0x6000127")]
	public FirstAppearance() { }

	[Address(RVA = "0xE19F18", Offset = "0xE19F18", Length = "0x31C")]
	[Token(Token = "0x6000125")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE19D9C", Offset = "0xE19D9C", Length = "0x17C")]
	[Token(Token = "0x6000124")]
	private void OnAfterTakeItem(InventoryCell item) { }

	[Address(RVA = "0xE19AF8", Offset = "0xE19AF8", Length = "0xC")]
	[Token(Token = "0x6000121")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE19C44", Offset = "0xE19C44", Length = "0x158")]
	[Token(Token = "0x6000123")]
	private void OnDisable() { }

	[Address(RVA = "0xE19B04", Offset = "0xE19B04", Length = "0x140")]
	[Token(Token = "0x6000122")]
	private void OnEnable() { }

	[Address(RVA = "0xE1A298", Offset = "0xE1A298", Length = "0xB8")]
	[Token(Token = "0x6000126")]
	private void OnSkipClick() { }

	[Address(RVA = "0xE19A04", Offset = "0xE19A04", Length = "0xF4")]
	[Token(Token = "0x6000120")]
	private void Start() { }

}

