//Type is in global namespace

[Token(Token = "0x200023B")]
public class HardEnemySettings : EnemySettings
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000932")]
	private readonly EnemySettings _settings; //Field offset: 0x18

	[Token(Token = "0x170001DE")]
	public virtual float LookAngle
	{
		[Address(RVA = "0xE843C8", Offset = "0xE843C8", Length = "0x1C")]
		[Token(Token = "0x6000BC2")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001DD")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE84398", Offset = "0xE84398", Length = "0x30")]
		[Token(Token = "0x6000BC1")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170001E1")]
	public virtual float SpeedHunting
	{
		[Address(RVA = "0xE84444", Offset = "0xE84444", Length = "0x30")]
		[Token(Token = "0x6000BC5")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170001E0")]
	public virtual float SpeedPatrol
	{
		[Address(RVA = "0xE84414", Offset = "0xE84414", Length = "0x30")]
		[Token(Token = "0x6000BC4")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170001DF")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE843E4", Offset = "0xE843E4", Length = "0x30")]
		[Token(Token = "0x6000BC3")]
		 get { } //Length: 48
	}

	[Address(RVA = "0xE83C48", Offset = "0xE83C48", Length = "0x38")]
	[Token(Token = "0x6000BC0")]
	public HardEnemySettings(EnemySettings settings) { }

	[Address(RVA = "0xE843C8", Offset = "0xE843C8", Length = "0x1C")]
	[Token(Token = "0x6000BC2")]
	public virtual float get_LookAngle() { }

	[Address(RVA = "0xE84398", Offset = "0xE84398", Length = "0x30")]
	[Token(Token = "0x6000BC1")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE84444", Offset = "0xE84444", Length = "0x30")]
	[Token(Token = "0x6000BC5")]
	public virtual float get_SpeedHunting() { }

	[Address(RVA = "0xE84414", Offset = "0xE84414", Length = "0x30")]
	[Token(Token = "0x6000BC4")]
	public virtual float get_SpeedPatrol() { }

	[Address(RVA = "0xE843E4", Offset = "0xE843E4", Length = "0x30")]
	[Token(Token = "0x6000BC3")]
	public virtual float get_StepsDistance() { }

}

