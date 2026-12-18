//Type is in global namespace

[Token(Token = "0x2000243")]
public class DefaultEnemySettings : EnemySettings
{

	[Token(Token = "0x170001F9")]
	public virtual float LookAngle
	{
		[Address(RVA = "0xE8475C", Offset = "0xE8475C", Length = "0xC")]
		[Token(Token = "0x6000BE5")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170001F8")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE84754", Offset = "0xE84754", Length = "0x8")]
		[Token(Token = "0x6000BE4")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001FC")]
	public virtual float SpeedHunting
	{
		[Address(RVA = "0xE84778", Offset = "0xE84778", Length = "0x8")]
		[Token(Token = "0x6000BE8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001FB")]
	public virtual float SpeedPatrol
	{
		[Address(RVA = "0xE84770", Offset = "0xE84770", Length = "0x8")]
		[Token(Token = "0x6000BE7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001FA")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE84768", Offset = "0xE84768", Length = "0x8")]
		[Token(Token = "0x6000BE6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE846DC", Offset = "0xE846DC", Length = "0x28")]
	[Token(Token = "0x6000BE3")]
	public DefaultEnemySettings(LocationType settingsType) { }

	[Address(RVA = "0xE8475C", Offset = "0xE8475C", Length = "0xC")]
	[Token(Token = "0x6000BE5")]
	public virtual float get_LookAngle() { }

	[Address(RVA = "0xE84754", Offset = "0xE84754", Length = "0x8")]
	[Token(Token = "0x6000BE4")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE84778", Offset = "0xE84778", Length = "0x8")]
	[Token(Token = "0x6000BE8")]
	public virtual float get_SpeedHunting() { }

	[Address(RVA = "0xE84770", Offset = "0xE84770", Length = "0x8")]
	[Token(Token = "0x6000BE7")]
	public virtual float get_SpeedPatrol() { }

	[Address(RVA = "0xE84768", Offset = "0xE84768", Length = "0x8")]
	[Token(Token = "0x6000BE6")]
	public virtual float get_StepsDistance() { }

}

