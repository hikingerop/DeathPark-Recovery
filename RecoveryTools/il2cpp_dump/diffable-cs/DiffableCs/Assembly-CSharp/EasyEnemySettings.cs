//Type is in global namespace

[Token(Token = "0x2000239")]
public class EasyEnemySettings : EnemySettings
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000930")]
	private readonly EnemySettings _settings; //Field offset: 0x18

	[Token(Token = "0x170001D4")]
	public virtual float LookAngle
	{
		[Address(RVA = "0xE84210", Offset = "0xE84210", Length = "0x1C")]
		[Token(Token = "0x6000BB6")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001D3")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE841E0", Offset = "0xE841E0", Length = "0x30")]
		[Token(Token = "0x6000BB5")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170001D7")]
	public virtual float SpeedHunting
	{
		[Address(RVA = "0xE8428C", Offset = "0xE8428C", Length = "0x30")]
		[Token(Token = "0x6000BB9")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170001D6")]
	public virtual float SpeedPatrol
	{
		[Address(RVA = "0xE8425C", Offset = "0xE8425C", Length = "0x30")]
		[Token(Token = "0x6000BB8")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170001D5")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE8422C", Offset = "0xE8422C", Length = "0x30")]
		[Token(Token = "0x6000BB7")]
		 get { } //Length: 48
	}

	[Address(RVA = "0xE83BD8", Offset = "0xE83BD8", Length = "0x38")]
	[Token(Token = "0x6000BB4")]
	public EasyEnemySettings(EnemySettings settings) { }

	[Address(RVA = "0xE84210", Offset = "0xE84210", Length = "0x1C")]
	[Token(Token = "0x6000BB6")]
	public virtual float get_LookAngle() { }

	[Address(RVA = "0xE841E0", Offset = "0xE841E0", Length = "0x30")]
	[Token(Token = "0x6000BB5")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE8428C", Offset = "0xE8428C", Length = "0x30")]
	[Token(Token = "0x6000BB9")]
	public virtual float get_SpeedHunting() { }

	[Address(RVA = "0xE8425C", Offset = "0xE8425C", Length = "0x30")]
	[Token(Token = "0x6000BB8")]
	public virtual float get_SpeedPatrol() { }

	[Address(RVA = "0xE8422C", Offset = "0xE8422C", Length = "0x30")]
	[Token(Token = "0x6000BB7")]
	public virtual float get_StepsDistance() { }

}

