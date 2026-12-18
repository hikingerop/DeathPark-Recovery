namespace UnityEngine;

[Token(Token = "0x2000017")]
internal class GUIStateObjects
{
	[Token(Token = "0x400009C")]
	private static Dictionary<Int32, Object> s_StateCache; //Field offset: 0x0

	[Address(RVA = "0x1A88C1C", Offset = "0x1A88C1C", Length = "0x8C")]
	[Token(Token = "0x6000135")]
	private static GUIStateObjects() { }

	[Address(RVA = "0x1A88AD4", Offset = "0x1A88AD4", Length = "0x148")]
	[Token(Token = "0x6000134")]
	internal static object GetStateObject(Type t, int controlID) { }

}

