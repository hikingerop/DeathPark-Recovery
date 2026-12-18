//Type is in global namespace

[Token(Token = "0x200017D")]
public class WalkJoystick : WalkBase
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400064C")]
	public JoystickWalk joystickWalk; //Field offset: 0x20

	[Address(RVA = "0xE52D20", Offset = "0xE52D20", Length = "0x8")]
	[Token(Token = "0x600074B")]
	public WalkJoystick() { }

	[Address(RVA = "0xE52C88", Offset = "0xE52C88", Length = "0x68")]
	[Token(Token = "0x600074A")]
	protected virtual Vector2 GetDeltaMovement() { }

}

