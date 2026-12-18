//Type is in global namespace

[Token(Token = "0x200014E")]
public static class Teleport
{

	[Address(RVA = "0xE3B244", Offset = "0xE3B244", Length = "0x1F8")]
	[Token(Token = "0x600065A")]
	public static void LocalMove(GameObject gameObject, GameObject from, GameObject to) { }

	[Address(RVA = "0xE3BC34", Offset = "0xE3BC34", Length = "0x1A8")]
	[Token(Token = "0x6000658")]
	public static void Move(GameObject gameObject, GameObject from, GameObject to) { }

	[Address(RVA = "0xE3BDDC", Offset = "0xE3BDDC", Length = "0x1D8")]
	[Token(Token = "0x6000659")]
	public static void Move(GameObject gameObject, GameObject from, GameObject to, Vector3 invert) { }

	[Address(RVA = "0xE44C60", Offset = "0xE44C60", Length = "0x120")]
	[Token(Token = "0x600065B")]
	public static void Move(GameObject gameObject, Vector3 destination) { }

}

