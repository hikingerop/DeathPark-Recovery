//Type is in global namespace

[Token(Token = "0x2000042")]
public class ClownFootsteps : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x400016F")]
	private AudioClip[] clipsConcrete; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000170")]
	private AudioClip[] clipsMud; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000171")]
	private AudioClip[] clipsMetal; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000172")]
	private AudioClip[] clipsWood; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000173")]
	private AudioClip[] clipsTrash; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000174")]
	private AudioSource audioSource; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000175")]
	private AudioClip clip; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000176")]
	private Animator animator; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000177")]
	public GameObject footstepsSource; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000178")]
	public float pitch; //Field offset: 0x68

	[Address(RVA = "0xE1900C", Offset = "0xE1900C", Length = "0x8")]
	[Token(Token = "0x6000110")]
	public ClownFootsteps() { }

	[Address(RVA = "0xE18BD8", Offset = "0xE18BD8", Length = "0x8C")]
	[Token(Token = "0x600010D")]
	private void Awake() { }

	[Address(RVA = "0xE18FCC", Offset = "0xE18FCC", Length = "0x40")]
	[Token(Token = "0x600010F")]
	private AudioClip GetRandomClip(AudioClip[] clips) { }

	[Address(RVA = "0xE18C64", Offset = "0xE18C64", Length = "0x368")]
	[Token(Token = "0x600010E")]
	public void Step() { }

}

