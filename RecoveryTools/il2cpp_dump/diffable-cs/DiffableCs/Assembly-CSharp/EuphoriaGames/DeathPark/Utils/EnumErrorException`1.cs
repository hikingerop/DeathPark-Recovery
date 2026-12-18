namespace EuphoriaGames.DeathPark.Utils;

[Token(Token = "0x20002FD")]
public class EnumErrorException : Exception
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C7C")]
	private readonly T <Error>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x170002F2")]
	public T Error
	{
		[Address(RVA = "0xFD3B88", Offset = "0xFD3B88", Length = "0x3C")]
		[CompilerGenerated]
		[Token(Token = "0x6001061")]
		 get { } //Length: 60
	}

	[Address(RVA = "0xFD3BC4", Offset = "0xFD3BC4", Length = "0x1B8")]
	[Token(Token = "0x6001062")]
	public EnumErrorException`1(T error) { }

	[Address(RVA = "0xFD3B88", Offset = "0xFD3B88", Length = "0x3C")]
	[CompilerGenerated]
	[Token(Token = "0x6001061")]
	public T get_Error() { }

}

