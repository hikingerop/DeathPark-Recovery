namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200000C")]
public class BallPusher : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000027")]
	public float Force; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000028")]
	public BallDemoBall TargetBall; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000029")]
	protected Vector2 _direction; //Field offset: 0x30

	[Address(RVA = "0x111812C", Offset = "0x111812C", Length = "0x10")]
	[Token(Token = "0x6000029")]
	public BallPusher() { }

	[Address(RVA = "0x1117ECC", Offset = "0x1117ECC", Length = "0x260")]
	[Token(Token = "0x6000028")]
	protected override void OnTriggerEnter2D(Collider2D collider) { }

}

