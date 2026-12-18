namespace UnityEngine;

[NativeHeader("Runtime/BaseClasses/TagManager.h")]
[Token(Token = "0x2000080")]
public struct SortingLayer
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000122")]
	private int m_Id; //Field offset: 0x0

	[Address(RVA = "0x19F2620", Offset = "0x19F2620", Length = "0x3C")]
	[FreeFunction("GetTagManager().GetSortingLayerValueFromUniqueID")]
	[Token(Token = "0x600016F")]
	public static int GetLayerValueFromID(int id) { }

}

