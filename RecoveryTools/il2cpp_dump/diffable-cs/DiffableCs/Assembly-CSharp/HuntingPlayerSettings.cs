//Type is in global namespace

[Token(Token = "0x200024D")]
public class HuntingPlayerSettings : PlayerSettings
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000941")]
	private readonly PlayerSettings _settings; //Field offset: 0x18

	[Token(Token = "0x17000219")]
	public virtual float HearbeatDistance
	{
		[Address(RVA = "0xE84B00", Offset = "0xE84B00", Length = "0x1C")]
		[Token(Token = "0x6000C0F")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000217")]
	public virtual float LookDistance
	{
		[Address(RVA = "0xE84AB4", Offset = "0xE84AB4", Length = "0x1C")]
		[Token(Token = "0x6000C0D")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000218")]
	public virtual float StepsDistance
	{
		[Address(RVA = "0xE84AD0", Offset = "0xE84AD0", Length = "0x30")]
		[Token(Token = "0x6000C0E")]
		 get { } //Length: 48
	}

	[Address(RVA = "0xE84A7C", Offset = "0xE84A7C", Length = "0x38")]
	[Token(Token = "0x6000C0C")]
	public HuntingPlayerSettings(PlayerSettings settings) { }

	[Address(RVA = "0xE84B00", Offset = "0xE84B00", Length = "0x1C")]
	[Token(Token = "0x6000C0F")]
	public virtual float get_HearbeatDistance() { }

	[Address(RVA = "0xE84AB4", Offset = "0xE84AB4", Length = "0x1C")]
	[Token(Token = "0x6000C0D")]
	public virtual float get_LookDistance() { }

	[Address(RVA = "0xE84AD0", Offset = "0xE84AD0", Length = "0x30")]
	[Token(Token = "0x6000C0E")]
	public virtual float get_StepsDistance() { }

}

