namespace UnityEngine.Rendering;

[Token(Token = "0x2000155")]
public sealed class LensFlareDataSRP : ScriptableObject
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006B8")]
	public LensFlareDataElementSRP[] elements; //Field offset: 0x18

	[Address(RVA = "0x192EC10", Offset = "0x192EC10", Length = "0x1C")]
	[Token(Token = "0x6000A8A")]
	public LensFlareDataSRP() { }

	[Address(RVA = "0x192EC2C", Offset = "0x192EC2C", Length = "0x58")]
	[Token(Token = "0x6000A8B")]
	public bool HasAModulateByLightColorElement() { }

}

