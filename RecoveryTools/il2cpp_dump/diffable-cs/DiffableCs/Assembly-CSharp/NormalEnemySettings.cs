//Type is in global namespace

[Token(Token = "0x200023C")]
public class NormalEnemySettings : EnemySettings
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000933")]
	private readonly EnemySettings _settings; //Field offset: 0x18

	[Token(Token = "0x170001E3")]
	public virtual float LookAngle
	{
		[Address(RVA = "0xE84490", Offset = "0xE84490", Length = "0x1C")]
		[Token(Token = "0x6000BC8")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001E2")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE84474", Offset = "0xE84474", Length = "0x1C")]
		[Token(Token = "0x6000BC7")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001E6")]
	public virtual float SpeedHunting
	{
		[Address(RVA = "0xE844E4", Offset = "0xE844E4", Length = "0x1C")]
		[Token(Token = "0x6000BCB")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001E5")]
	public virtual float SpeedPatrol
	{
		[Address(RVA = "0xE844C8", Offset = "0xE844C8", Length = "0x1C")]
		[Token(Token = "0x6000BCA")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001E4")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE844AC", Offset = "0xE844AC", Length = "0x1C")]
		[Token(Token = "0x6000BC9")]
		 get { } //Length: 28
	}

	[Address(RVA = "0xE83C10", Offset = "0xE83C10", Length = "0x38")]
	[Token(Token = "0x6000BC6")]
	public NormalEnemySettings(EnemySettings settings) { }

	[Address(RVA = "0xE84490", Offset = "0xE84490", Length = "0x1C")]
	[Token(Token = "0x6000BC8")]
	public virtual float get_LookAngle() { }

	[Address(RVA = "0xE84474", Offset = "0xE84474", Length = "0x1C")]
	[Token(Token = "0x6000BC7")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE844E4", Offset = "0xE844E4", Length = "0x1C")]
	[Token(Token = "0x6000BCB")]
	public virtual float get_SpeedHunting() { }

	[Address(RVA = "0xE844C8", Offset = "0xE844C8", Length = "0x1C")]
	[Token(Token = "0x6000BCA")]
	public virtual float get_SpeedPatrol() { }

	[Address(RVA = "0xE844AC", Offset = "0xE844AC", Length = "0x1C")]
	[Token(Token = "0x6000BC9")]
	public virtual float get_StepsDistance() { }

}

