//Type is in global namespace

[Token(Token = "0x2000180")]
public class LookJoystick : LookBase
{
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000654")]
	public JoystickLook joystickLook; //Field offset: 0x40

	[Address(RVA = "0xE53058", Offset = "0xE53058", Length = "0x14")]
	[Token(Token = "0x6000752")]
	public LookJoystick() { }

	[Address(RVA = "0xE53040", Offset = "0xE53040", Length = "0x18")]
	[Token(Token = "0x6000751")]
	protected virtual Vector2 GetDeltaRotation() { }

}

