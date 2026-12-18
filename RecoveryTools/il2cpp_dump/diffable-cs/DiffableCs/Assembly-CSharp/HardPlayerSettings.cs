//Type is in global namespace

[Token(Token = "0x200023F")]
public class HardPlayerSettings : PlayerSettings
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000936")]
	private readonly PlayerSettings _settings; //Field offset: 0x18

	[Token(Token = "0x170001EF")]
	public virtual float HearbeatDistance
	{
		[Address(RVA = "0xE84644", Offset = "0xE84644", Length = "0x1C")]
		[Token(Token = "0x6000BD7")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001ED")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE845F8", Offset = "0xE845F8", Length = "0x1C")]
		[Token(Token = "0x6000BD5")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001EE")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE84614", Offset = "0xE84614", Length = "0x30")]
		[Token(Token = "0x6000BD6")]
		 get { } //Length: 48
	}

	[Address(RVA = "0xE83E98", Offset = "0xE83E98", Length = "0x38")]
	[Token(Token = "0x6000BD4")]
	public HardPlayerSettings(PlayerSettings settings) { }

	[Address(RVA = "0xE84644", Offset = "0xE84644", Length = "0x1C")]
	[Token(Token = "0x6000BD7")]
	public virtual float get_HearbeatDistance() { }

	[Address(RVA = "0xE845F8", Offset = "0xE845F8", Length = "0x1C")]
	[Token(Token = "0x6000BD5")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE84614", Offset = "0xE84614", Length = "0x30")]
	[Token(Token = "0x6000BD6")]
	public virtual float get_StepsDistance() { }

}

