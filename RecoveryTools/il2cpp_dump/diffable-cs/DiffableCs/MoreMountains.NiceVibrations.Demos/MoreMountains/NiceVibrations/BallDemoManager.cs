namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200000A")]
public class BallDemoManager : DemoManager
{
	[FieldOffset(Offset = "0x38")]
	[Header("Ball")]
	[Token(Token = "0x4000024")]
	public Vector2 Gravity; //Field offset: 0x38

	[Address(RVA = "0x1117DC4", Offset = "0x1117DC4", Length = "0x14")]
	[Token(Token = "0x6000025")]
	public BallDemoManager() { }

	[Address(RVA = "0x1117D5C", Offset = "0x1117D5C", Length = "0x68")]
	[Token(Token = "0x6000024")]
	protected override void Start() { }

}

