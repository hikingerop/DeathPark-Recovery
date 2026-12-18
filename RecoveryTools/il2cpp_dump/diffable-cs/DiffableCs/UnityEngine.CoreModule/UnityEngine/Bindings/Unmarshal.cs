namespace UnityEngine.Bindings;

[Token(Token = "0x20001E2")]
[VisibleToOtherModules]
internal struct Unmarshal
{

	[Address(RVA = "0x1A44AB8", Offset = "0x1A44AB8", Length = "0x3C")]
	[Token(Token = "0x6000D29")]
	public static GCHandle FromIntPtrUnsafe(IntPtr gcHandle) { }

	[Address(RVA = "0xF5CFF4", Offset = "0xF5CFF4", Length = "0xBC")]
	[Token(Token = "0x6000D28")]
	public static T UnmarshalUnityObject(IntPtr gcHandlePtr) { }

}

