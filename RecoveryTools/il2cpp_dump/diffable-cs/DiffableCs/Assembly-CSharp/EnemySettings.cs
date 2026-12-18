//Type is in global namespace

[Token(Token = "0x2000244")]
public abstract class EnemySettings
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000938")]
	private readonly LocationType <SettingsType>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x170001FF")]
	public abstract float LookAngle
	{
		[Token(Token = "0x6000BEB")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170001FE")]
	public abstract float LookDistance
	{
		[Token(Token = "0x6000BEA")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170001FD")]
	public LocationType SettingsType
	{
		[Address(RVA = "0xE84780", Offset = "0xE84780", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000BE9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000202")]
	public abstract float SpeedHunting
	{
		[Token(Token = "0x6000BEE")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000201")]
	public abstract float SpeedPatrol
	{
		[Token(Token = "0x6000BED")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000200")]
	public abstract float StepsDistance
	{
		[Token(Token = "0x6000BEC")]
		 get { } //Length: 0
	}

	[Address(RVA = "0xE841B8", Offset = "0xE841B8", Length = "0x28")]
	[Token(Token = "0x6000BEF")]
	public EnemySettings(LocationType settingsType) { }

	[Token(Token = "0x6000BEB")]
	public abstract float get_LookAngle() { }

	[Token(Token = "0x6000BEA")]
	public abstract float get_LookDistance() { }

	[Address(RVA = "0xE84780", Offset = "0xE84780", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000BE9")]
	public LocationType get_SettingsType() { }

	[Token(Token = "0x6000BEE")]
	public abstract float get_SpeedHunting() { }

	[Token(Token = "0x6000BED")]
	public abstract float get_SpeedPatrol() { }

	[Token(Token = "0x6000BEC")]
	public abstract float get_StepsDistance() { }

	[Address(RVA = "0xE84788", Offset = "0xE84788", Length = "0xB0")]
	[Token(Token = "0x6000BF0")]
	public static EnemySettings GetSettings(LocationType settingsType) { }

}

