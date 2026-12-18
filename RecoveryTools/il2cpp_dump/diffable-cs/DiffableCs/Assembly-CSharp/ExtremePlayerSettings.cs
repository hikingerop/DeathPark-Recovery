//Type is in global namespace

[Token(Token = "0x200023E")]
public class ExtremePlayerSettings : PlayerSettings
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000935")]
	private readonly PlayerSettings _settings; //Field offset: 0x18

	[Token(Token = "0x170001EC")]
	public virtual float HearbeatDistance
	{
		[Address(RVA = "0xE845DC", Offset = "0xE845DC", Length = "0x1C")]
		[Token(Token = "0x6000BD3")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001EA")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE84590", Offset = "0xE84590", Length = "0x1C")]
		[Token(Token = "0x6000BD1")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170001EB")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE845AC", Offset = "0xE845AC", Length = "0x30")]
		[Token(Token = "0x6000BD2")]
		 get { } //Length: 48
	}

	[Address(RVA = "0xE83ED0", Offset = "0xE83ED0", Length = "0x38")]
	[Token(Token = "0x6000BD0")]
	public ExtremePlayerSettings(PlayerSettings settings) { }

	[Address(RVA = "0xE845DC", Offset = "0xE845DC", Length = "0x1C")]
	[Token(Token = "0x6000BD3")]
	public virtual float get_HearbeatDistance() { }

	[Address(RVA = "0xE84590", Offset = "0xE84590", Length = "0x1C")]
	[Token(Token = "0x6000BD1")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE845AC", Offset = "0xE845AC", Length = "0x30")]
	[Token(Token = "0x6000BD2")]
	public virtual float get_StepsDistance() { }

}

