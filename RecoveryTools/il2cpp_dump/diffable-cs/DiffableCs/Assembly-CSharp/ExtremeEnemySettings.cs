//Type is in global namespace

[Token(Token = "0x200023A")]
public class ExtremeEnemySettings : EnemySettings
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000931")]
	private readonly EnemySettings _settings; //Field offset: 0x18

	[Token(Token = "0x170001D9")]
	public virtual float LookAngle
	{
		[Address(RVA = "0xE842EC", Offset = "0xE842EC", Length = "0x1C")]
		[Token(Token = "0x6000BBC")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001D8")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE842BC", Offset = "0xE842BC", Length = "0x30")]
		[Token(Token = "0x6000BBB")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170001DC")]
	public virtual float SpeedHunting
	{
		[Address(RVA = "0xE84368", Offset = "0xE84368", Length = "0x30")]
		[Token(Token = "0x6000BBF")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170001DB")]
	public virtual float SpeedPatrol
	{
		[Address(RVA = "0xE84338", Offset = "0xE84338", Length = "0x30")]
		[Token(Token = "0x6000BBE")]
		 get { } //Length: 48
	}

	[Token(Token = "0x170001DA")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE84308", Offset = "0xE84308", Length = "0x30")]
		[Token(Token = "0x6000BBD")]
		 get { } //Length: 48
	}

	[Address(RVA = "0xE83C80", Offset = "0xE83C80", Length = "0x38")]
	[Token(Token = "0x6000BBA")]
	public ExtremeEnemySettings(EnemySettings settings) { }

	[Address(RVA = "0xE842EC", Offset = "0xE842EC", Length = "0x1C")]
	[Token(Token = "0x6000BBC")]
	public virtual float get_LookAngle() { }

	[Address(RVA = "0xE842BC", Offset = "0xE842BC", Length = "0x30")]
	[Token(Token = "0x6000BBB")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE84368", Offset = "0xE84368", Length = "0x30")]
	[Token(Token = "0x6000BBF")]
	public virtual float get_SpeedHunting() { }

	[Address(RVA = "0xE84338", Offset = "0xE84338", Length = "0x30")]
	[Token(Token = "0x6000BBE")]
	public virtual float get_SpeedPatrol() { }

	[Address(RVA = "0xE84308", Offset = "0xE84308", Length = "0x30")]
	[Token(Token = "0x6000BBD")]
	public virtual float get_StepsDistance() { }

}

