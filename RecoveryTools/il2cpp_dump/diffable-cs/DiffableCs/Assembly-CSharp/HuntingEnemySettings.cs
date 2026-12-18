//Type is in global namespace

[Token(Token = "0x2000245")]
public class HuntingEnemySettings : EnemySettings
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000939")]
	private readonly EnemySettings _settings; //Field offset: 0x18

	[Token(Token = "0x17000204")]
	public virtual float LookAngle
	{
		[Address(RVA = "0xE84918", Offset = "0xE84918", Length = "0x1C")]
		[Token(Token = "0x6000BF3")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000203")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE848E8", Offset = "0xE848E8", Length = "0x30")]
		[Token(Token = "0x6000BF2")]
		 get { } //Length: 48
	}

	[Token(Token = "0x17000207")]
	public virtual float SpeedHunting
	{
		[Address(RVA = "0xE8496C", Offset = "0xE8496C", Length = "0x1C")]
		[Token(Token = "0x6000BF6")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000206")]
	public virtual float SpeedPatrol
	{
		[Address(RVA = "0xE84950", Offset = "0xE84950", Length = "0x1C")]
		[Token(Token = "0x6000BF5")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000205")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE84934", Offset = "0xE84934", Length = "0x1C")]
		[Token(Token = "0x6000BF4")]
		 get { } //Length: 28
	}

	[Address(RVA = "0xE848B0", Offset = "0xE848B0", Length = "0x38")]
	[Token(Token = "0x6000BF1")]
	public HuntingEnemySettings(EnemySettings settings) { }

	[Address(RVA = "0xE84918", Offset = "0xE84918", Length = "0x1C")]
	[Token(Token = "0x6000BF3")]
	public virtual float get_LookAngle() { }

	[Address(RVA = "0xE848E8", Offset = "0xE848E8", Length = "0x30")]
	[Token(Token = "0x6000BF2")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE8496C", Offset = "0xE8496C", Length = "0x1C")]
	[Token(Token = "0x6000BF6")]
	public virtual float get_SpeedHunting() { }

	[Address(RVA = "0xE84950", Offset = "0xE84950", Length = "0x1C")]
	[Token(Token = "0x6000BF5")]
	public virtual float get_SpeedPatrol() { }

	[Address(RVA = "0xE84934", Offset = "0xE84934", Length = "0x1C")]
	[Token(Token = "0x6000BF4")]
	public virtual float get_StepsDistance() { }

}

