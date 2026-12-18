namespace UnityEngine;

[NativeHeader("Modules/IMGUI/GUIState.h")]
[Token(Token = "0x2000027")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal class ObjectGUIState : IDisposable
{
	[Token(Token = "0x2000028")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A91A18", Offset = "0x1A91A18", Length = "0x14")]
		[Token(Token = "0x6000218")]
		public static IntPtr ConvertToNative(ObjectGUIState objectGUIState) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000FD")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Address(RVA = "0x1A917D0", Offset = "0x1A917D0", Length = "0x44")]
	[Token(Token = "0x6000212")]
	public ObjectGUIState() { }

	[Address(RVA = "0x1A918D0", Offset = "0x1A918D0", Length = "0x4C")]
	[Token(Token = "0x6000215")]
	private void Destroy() { }

	[Address(RVA = "0x1A9183C", Offset = "0x1A9183C", Length = "0x94")]
	[Token(Token = "0x6000213")]
	public override void Dispose() { }

	[Address(RVA = "0x1A9191C", Offset = "0x1A9191C", Length = "0xC0")]
	[Token(Token = "0x6000214")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A91814", Offset = "0x1A91814", Length = "0x28")]
	[Token(Token = "0x6000216")]
	private static IntPtr Internal_Create() { }

	[Address(RVA = "0x1A919DC", Offset = "0x1A919DC", Length = "0x3C")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x6000217")]
	private static void Internal_Destroy(IntPtr ptr) { }

}

