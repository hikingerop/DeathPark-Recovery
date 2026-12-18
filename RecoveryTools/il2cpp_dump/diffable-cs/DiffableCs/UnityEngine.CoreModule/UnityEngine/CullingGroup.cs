namespace UnityEngine;

[NativeHeader("Runtime/Export/Camera/CullingGroup.bindings.h")]
[Token(Token = "0x200009B")]
public class CullingGroup
{
	[Token(Token = "0x200009C")]
	internal sealed class StateChanged : MulticastDelegate
	{

		[Address(RVA = "0x19F8F8C", Offset = "0x19F8F8C", Length = "0x8C")]
		[Token(Token = "0x600026A")]
		public StateChanged(object object, IntPtr method) { }

		[Address(RVA = "0x19F9018", Offset = "0x19F9018", Length = "0x14")]
		[Token(Token = "0x600026B")]
		public override void Invoke(CullingGroupEvent sphere) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001DA")]
	internal IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001DB")]
	private StateChanged m_OnStateChanged; //Field offset: 0x18

	[Address(RVA = "0x19F8F30", Offset = "0x19F8F30", Length = "0x5C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000269")]
	private static void SendEvents(CullingGroup cullingGroup, IntPtr eventsPtr, int count) { }

}

