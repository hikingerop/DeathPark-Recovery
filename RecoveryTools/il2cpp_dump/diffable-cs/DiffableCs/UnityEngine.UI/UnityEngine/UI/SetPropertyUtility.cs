namespace UnityEngine.UI;

[Token(Token = "0x200006C")]
internal static class SetPropertyUtility
{

	[Address(RVA = "0xF4FFB0", Offset = "0xF4FFB0", Length = "0x50")]
	[Token(Token = "0x6000465")]
	public static bool SetClass(ref T currentValue, T newValue) { }

	[Address(RVA = "0x1CF6F8C", Offset = "0x1CF6F8C", Length = "0x4C")]
	[Token(Token = "0x6000463")]
	public static bool SetColor(ref Color currentValue, Color newValue) { }

	[Address(RVA = "0xF50000", Offset = "0xF50000", Length = "0x14C")]
	[Token(Token = "0x6000464")]
	public static bool SetStruct(ref T currentValue, T newValue) { }

}

