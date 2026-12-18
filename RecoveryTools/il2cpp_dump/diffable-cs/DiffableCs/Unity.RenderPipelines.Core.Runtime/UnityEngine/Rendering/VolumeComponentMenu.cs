namespace UnityEngine.Rendering;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = False)]
[Token(Token = "0x20001E5")]
public class VolumeComponentMenu : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000940")]
	public readonly string menu; //Field offset: 0x10

	[Address(RVA = "0x19581E0", Offset = "0x19581E0", Length = "0x28")]
	[Token(Token = "0x6000DF3")]
	public VolumeComponentMenu(string menu) { }

}

