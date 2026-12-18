//Type is in global namespace

[Token(Token = "0x2000248")]
public class TentEnemySettings : DefaultEnemySettings
{

	[Token(Token = "0x1700020E")]
	public virtual float LookAngle
	{
		[Address(RVA = "0xE849B8", Offset = "0xE849B8", Length = "0xC")]
		[Token(Token = "0x6000C00")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700020D")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE849B0", Offset = "0xE849B0", Length = "0x8")]
		[Token(Token = "0x6000BFF")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700020F")]
	public virtual float SpeedHunting
	{
		[Address(RVA = "0xE849C4", Offset = "0xE849C4", Length = "0x8")]
		[Token(Token = "0x6000C01")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE84888", Offset = "0xE84888", Length = "0x28")]
	[Token(Token = "0x6000BFE")]
	public TentEnemySettings(LocationType settingsType) { }

	[Address(RVA = "0xE849B8", Offset = "0xE849B8", Length = "0xC")]
	[Token(Token = "0x6000C00")]
	public virtual float get_LookAngle() { }

	[Address(RVA = "0xE849B0", Offset = "0xE849B0", Length = "0x8")]
	[Token(Token = "0x6000BFF")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE849C4", Offset = "0xE849C4", Length = "0x8")]
	[Token(Token = "0x6000C01")]
	public virtual float get_SpeedHunting() { }

}

