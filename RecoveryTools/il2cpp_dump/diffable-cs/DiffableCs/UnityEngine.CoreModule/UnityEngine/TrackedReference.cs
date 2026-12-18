namespace UnityEngine;

[Token(Token = "0x2000191")]
[UsedByNativeCode]
public class TrackedReference
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005F7")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.AnimationModule"})]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Address(RVA = "0x1A36A60", Offset = "0x1A36A60", Length = "0x8")]
	[Token(Token = "0x6000AE6")]
	protected TrackedReference() { }

	[Address(RVA = "0x1A36AB4", Offset = "0x1A36AB4", Length = "0xC0")]
	[Token(Token = "0x6000AE8")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x1A36B74", Offset = "0x1A36B74", Length = "0xC")]
	[Token(Token = "0x6000AE9")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A36A68", Offset = "0x1A36A68", Length = "0x4C")]
	[Token(Token = "0x6000AE7")]
	public static bool op_Equality(TrackedReference x, TrackedReference y) { }

}

