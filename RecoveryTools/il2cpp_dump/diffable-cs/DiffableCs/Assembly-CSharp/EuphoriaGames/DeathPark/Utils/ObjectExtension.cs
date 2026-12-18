namespace EuphoriaGames.DeathPark.Utils;

[Extension]
[Token(Token = "0x2000304")]
public static class ObjectExtension
{

	[Address(RVA = "0xF421DC", Offset = "0xF421DC", Length = "0x110")]
	[Extension]
	[Token(Token = "0x6001081")]
	public static T Also(T self, Action<T> block) { }

	[Address(RVA = "0xF422EC", Offset = "0xF422EC", Length = "0x188")]
	[Extension]
	[Token(Token = "0x6001083")]
	public static string GetDisplayTypeName(T self) { }

	[Address(RVA = "0xF42474", Offset = "0xF42474", Length = "0x118")]
	[Extension]
	[Token(Token = "0x6001080")]
	public static bool TryCast(I input, out R result) { }

	[Address(RVA = "0xF4258C", Offset = "0xF4258C", Length = "0x16C")]
	[Extension]
	[Token(Token = "0x6001082")]
	public static bool TryGetValue(Nullable<T> self, out T result) { }

}

