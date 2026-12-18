//Type is in global namespace

[Extension]
[Token(Token = "0x2000143")]
public static class TransformExtention
{

	[Address(RVA = "0xE43CF8", Offset = "0xE43CF8", Length = "0x14")]
	[Extension]
	[Token(Token = "0x600060F")]
	public static void SetEulerAngles(Transform transform, float x, float y, float z) { }

	[Address(RVA = "0xE43D0C", Offset = "0xE43D0C", Length = "0x4C")]
	[Extension]
	[Token(Token = "0x6000610")]
	public static void SetY(Transform transform, float y) { }

}

