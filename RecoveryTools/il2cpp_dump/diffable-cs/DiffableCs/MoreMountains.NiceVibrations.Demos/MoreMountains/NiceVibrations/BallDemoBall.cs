namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000009")]
public class BallDemoBall : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000019")]
	public bool HapticsEnabled; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400001A")]
	public ParticleSystem HitParticles; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400001B")]
	public ParticleSystem HitPusherParticles; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400001C")]
	public LayerMask WallMask; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400001D")]
	public LayerMask PusherMask; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400001E")]
	public MMUIShaker LogoShaker; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400001F")]
	public AudioSource TransientAudioSource; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000020")]
	protected Rigidbody2D _rigidBody; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000021")]
	protected float _lastRaycastTimestamp; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000022")]
	protected Animator _ballAnimator; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000023")]
	protected int _hitAnimationParameter; //Field offset: 0x68

	[Address(RVA = "0x1117D4C", Offset = "0x1117D4C", Length = "0x10")]
	[Token(Token = "0x6000023")]
	public BallDemoBall() { }

	[Address(RVA = "0x1117688", Offset = "0x1117688", Length = "0xFC")]
	[Token(Token = "0x600001D")]
	protected override void Awake() { }

	[Address(RVA = "0x1117A78", Offset = "0x1117A78", Length = "0xA0")]
	[Token(Token = "0x6000020")]
	protected override void HitBottom() { }

	[Address(RVA = "0x1117C60", Offset = "0x1117C60", Length = "0xEC")]
	[Token(Token = "0x6000022")]
	public override void HitPusher() { }

	[Address(RVA = "0x1117B18", Offset = "0x1117B18", Length = "0x148")]
	[Token(Token = "0x6000021")]
	protected override void HitWall() { }

	[Address(RVA = "0x1117784", Offset = "0x1117784", Length = "0x98")]
	[Token(Token = "0x600001E")]
	protected override void OnCollisionEnter2D(Collision2D collision) { }

	[Address(RVA = "0x111781C", Offset = "0x111781C", Length = "0x25C")]
	[Token(Token = "0x600001F")]
	protected override void Update() { }

}

