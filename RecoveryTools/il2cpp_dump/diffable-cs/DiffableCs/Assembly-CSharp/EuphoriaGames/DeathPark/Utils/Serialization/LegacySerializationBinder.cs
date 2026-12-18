namespace EuphoriaGames.DeathPark.Utils.Serialization;

[Token(Token = "0x200030D")]
public class LegacySerializationBinder : SerializationBinder
{
	[Token(Token = "0x4000CA2")]
	public static readonly LegacySerializationBinder Instance; //Field offset: 0x0

	[Address(RVA = "0xEAEA28", Offset = "0xEAEA28", Length = "0x5C")]
	[Token(Token = "0x60010B1")]
	private static LegacySerializationBinder() { }

	[Address(RVA = "0xEAEA20", Offset = "0xEAEA20", Length = "0x8")]
	[Token(Token = "0x60010B0")]
	public LegacySerializationBinder() { }

	[Address(RVA = "0xEAE7D4", Offset = "0xEAE7D4", Length = "0x24C")]
	[Token(Token = "0x60010AF")]
	public virtual Type BindToType(string assemblyName, string typeName) { }

}

