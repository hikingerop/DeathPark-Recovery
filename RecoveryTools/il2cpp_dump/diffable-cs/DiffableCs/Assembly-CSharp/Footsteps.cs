//Type is in global namespace

[Token(Token = "0x20000DF")]
public class Footsteps : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40003BD")]
	private AudioClip[] clipsConcrete; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40003BE")]
	private AudioClip[] clipsMud; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x40003BF")]
	private AudioClip[] clipsMetal; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x40003C0")]
	private AudioClip[] clipsWood; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x40003C1")]
	private AudioClip[] clipsTrash; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x40003C2")]
	private AudioClip[] сlipsSitFoot; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x40003C3")]
	private AudioClip[] сlipsSitHand; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x40003C4")]
	private AudioClip[] сlipsVentilationHand; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x40003C5")]
	private AudioClip[] сlipsVentilationFoot; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40003C6")]
	private AudioSource audioSource; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40003C7")]
	private AudioClip clip; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40003C8")]
	private Player player; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40003C9")]
	public GameObject footstepsSource; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40003CA")]
	public float level; //Field offset: 0x88

	[Address(RVA = "0xE34E28", Offset = "0xE34E28", Length = "0x8")]
	[Token(Token = "0x6000422")]
	public Footsteps() { }

	[Address(RVA = "0xE3468C", Offset = "0xE3468C", Length = "0x8C")]
	[Token(Token = "0x600041D")]
	private void Awake() { }

	[Address(RVA = "0xE34994", Offset = "0xE34994", Length = "0x40")]
	[Token(Token = "0x6000420")]
	private AudioClip GetRandomClip(AudioClip[] clips) { }

	[Address(RVA = "0xE34718", Offset = "0xE34718", Length = "0x27C")]
	[Token(Token = "0x600041E")]
	private void SelectSound(RaycastHit hit) { }

	[Address(RVA = "0xE34B48", Offset = "0xE34B48", Length = "0x2E0")]
	[Token(Token = "0x6000421")]
	public void SitStep(int i) { }

	[Address(RVA = "0xE349D4", Offset = "0xE349D4", Length = "0x174")]
	[Token(Token = "0x600041F")]
	public void Step() { }

}

