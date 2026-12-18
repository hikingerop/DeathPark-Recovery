//Type is in global namespace

[Token(Token = "0x20000B3")]
public class DoorClosed : DoorBase
{
	[Token(Token = "0x400030F")]
	private static DoorClosed _instanse; //Field offset: 0x0
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400030E")]
	private float _rotationAngle; //Field offset: 0x14

	[Token(Token = "0x17000085")]
	public static DoorClosed Instanse
	{
		[Address(RVA = "0xE2C3EC", Offset = "0xE2C3EC", Length = "0x64")]
		[Token(Token = "0x6000351")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000086")]
	public virtual bool IsOpen
	{
		[Address(RVA = "0xE2D0A4", Offset = "0xE2D0A4", Length = "0x8")]
		[Token(Token = "0x6000352")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE2D040", Offset = "0xE2D040", Length = "0x64")]
	[Token(Token = "0x6000350")]
	private DoorClosed() { }

	[Address(RVA = "0xE2D1F0", Offset = "0xE2D1F0", Length = "0x11C")]
	[Token(Token = "0x6000356")]
	private void DefineRotationAngle(Door door) { }

	[Address(RVA = "0xE2D0AC", Offset = "0xE2D0AC", Length = "0x4")]
	[Token(Token = "0x6000353")]
	public virtual void EnterState(Door door) { }

	[Address(RVA = "0xE2D0B0", Offset = "0xE2D0B0", Length = "0x4")]
	[Token(Token = "0x6000354")]
	public virtual void ExitState(Door door) { }

	[Address(RVA = "0xE2C3EC", Offset = "0xE2C3EC", Length = "0x64")]
	[Token(Token = "0x6000351")]
	public static DoorClosed get_Instanse() { }

	[Address(RVA = "0xE2D0A4", Offset = "0xE2D0A4", Length = "0x8")]
	[Token(Token = "0x6000352")]
	public virtual bool get_IsOpen() { }

	[Address(RVA = "0xE2D0B4", Offset = "0xE2D0B4", Length = "0x13C")]
	[Token(Token = "0x6000355")]
	public virtual void UpdateState(Door door) { }

}

