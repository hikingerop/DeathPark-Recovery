//Type is in global namespace

[Token(Token = "0x2000006")]
public class AnimatorClownSpeedController : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000005")]
	private Enemy _enemy; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000006")]
	private Animator _animator; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000007")]
	public float horizontalSpeed; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000008")]
	public float animatorSpeed; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000009")]
	public float deltaAnimatorMax; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400000A")]
	public float deltaSpeedMax; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400000B")]
	public float animatorSpeedMin; //Field offset: 0x40

	[Address(RVA = "0xE0DFF4", Offset = "0xE0DFF4", Length = "0x8")]
	[Token(Token = "0x600000D")]
	public AnimatorClownSpeedController() { }

	[Address(RVA = "0xE0DED4", Offset = "0xE0DED4", Length = "0x8C")]
	[Token(Token = "0x600000B")]
	private void Start() { }

	[Address(RVA = "0xE0DF60", Offset = "0xE0DF60", Length = "0x94")]
	[Token(Token = "0x600000C")]
	private void Update() { }

}

