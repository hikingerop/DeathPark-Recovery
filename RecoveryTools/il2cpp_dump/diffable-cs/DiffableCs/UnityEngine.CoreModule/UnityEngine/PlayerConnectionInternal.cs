namespace UnityEngine;

[NativeHeader("Runtime/Export/PlayerConnection/PlayerConnectionInternal.bindings.h")]
[Token(Token = "0x2000135")]
internal class PlayerConnectionInternal : IPlayerEditorConnectionNative
{

	[Address(RVA = "0x1A2906C", Offset = "0x1A2906C", Length = "0x8")]
	[Token(Token = "0x600092F")]
	public PlayerConnectionInternal() { }

	[Address(RVA = "0x1A28F24", Offset = "0x1A28F24", Length = "0x28")]
	[FreeFunction("PlayerConnection_Bindings::DisconnectAll")]
	[Token(Token = "0x600092E")]
	private static void DisconnectAll() { }

	[Address(RVA = "0x1A28E84", Offset = "0x1A28E84", Length = "0x28")]
	[FreeFunction("PlayerConnection_Bindings::Initialize")]
	[Token(Token = "0x6000928")]
	private static void Initialize() { }

	[Address(RVA = "0x1A28ED4", Offset = "0x1A28ED4", Length = "0x28")]
	[FreeFunction("PlayerConnection_Bindings::IsConnected")]
	[Token(Token = "0x6000927")]
	private static bool IsConnected() { }

	[Address(RVA = "0x1A28AAC", Offset = "0x1A28AAC", Length = "0x28")]
	[FreeFunction("PlayerConnection_Bindings::PollInternal")]
	[Token(Token = "0x600092D")]
	private static void PollInternal() { }

	[Address(RVA = "0x1A28B30", Offset = "0x1A28B30", Length = "0x168")]
	[FreeFunction("PlayerConnection_Bindings::RegisterInternal")]
	[Token(Token = "0x6000929")]
	private static void RegisterInternal(string messageId) { }

	[Address(RVA = "0x1A28F4C", Offset = "0x1A28F4C", Length = "0x3C")]
	[Token(Token = "0x6000930")]
	private static void RegisterInternal_Injected(ref ManagedSpanWrapper messageId) { }

	[Address(RVA = "0x1A28584", Offset = "0x1A28584", Length = "0x1F8")]
	[FreeFunction("PlayerConnection_Bindings::SendMessage")]
	[Token(Token = "0x600092B")]
	private static void SendMessage(string messageId, Byte[] data, int playerId) { }

	[Address(RVA = "0x1A28FC4", Offset = "0x1A28FC4", Length = "0x54")]
	[Token(Token = "0x6000932")]
	private static void SendMessage_Injected(ref ManagedSpanWrapper messageId, ref ManagedSpanWrapper data, int playerId) { }

	[Address(RVA = "0x1A28880", Offset = "0x1A28880", Length = "0x204")]
	[FreeFunction("PlayerConnection_Bindings::TrySendMessage")]
	[Token(Token = "0x600092C")]
	private static bool TrySendMessage(string messageId, Byte[] data, int playerId) { }

	[Address(RVA = "0x1A29018", Offset = "0x1A29018", Length = "0x54")]
	[Token(Token = "0x6000933")]
	private static bool TrySendMessage_Injected(ref ManagedSpanWrapper messageId, ref ManagedSpanWrapper data, int playerId) { }

	[Address(RVA = "0x1A28EFC", Offset = "0x1A28EFC", Length = "0x28")]
	[Token(Token = "0x6000926")]
	private override void UnityEngine.IPlayerEditorConnectionNative.DisconnectAll() { }

	[Address(RVA = "0x1A28E5C", Offset = "0x1A28E5C", Length = "0x28")]
	[Token(Token = "0x6000924")]
	private override void UnityEngine.IPlayerEditorConnectionNative.Initialize() { }

	[Address(RVA = "0x1A28EAC", Offset = "0x1A28EAC", Length = "0x28")]
	[Token(Token = "0x6000925")]
	private override bool UnityEngine.IPlayerEditorConnectionNative.IsConnected() { }

	[Address(RVA = "0x1A28A84", Offset = "0x1A28A84", Length = "0x28")]
	[Token(Token = "0x6000921")]
	private override void UnityEngine.IPlayerEditorConnectionNative.Poll() { }

	[Address(RVA = "0x1A28AD4", Offset = "0x1A28AD4", Length = "0x5C")]
	[Token(Token = "0x6000922")]
	private override void UnityEngine.IPlayerEditorConnectionNative.RegisterInternal(Guid messageId) { }

	[Address(RVA = "0x1A28484", Offset = "0x1A28484", Length = "0x100")]
	[Token(Token = "0x600091F")]
	private override void UnityEngine.IPlayerEditorConnectionNative.SendMessage(Guid messageId, Byte[] data, int playerId) { }

	[Address(RVA = "0x1A2877C", Offset = "0x1A2877C", Length = "0x104")]
	[Token(Token = "0x6000920")]
	private override bool UnityEngine.IPlayerEditorConnectionNative.TrySendMessage(Guid messageId, Byte[] data, int playerId) { }

	[Address(RVA = "0x1A28C98", Offset = "0x1A28C98", Length = "0x5C")]
	[Token(Token = "0x6000923")]
	private override void UnityEngine.IPlayerEditorConnectionNative.UnregisterInternal(Guid messageId) { }

	[Address(RVA = "0x1A28CF4", Offset = "0x1A28CF4", Length = "0x168")]
	[FreeFunction("PlayerConnection_Bindings::UnregisterInternal")]
	[Token(Token = "0x600092A")]
	private static void UnregisterInternal(string messageId) { }

	[Address(RVA = "0x1A28F88", Offset = "0x1A28F88", Length = "0x3C")]
	[Token(Token = "0x6000931")]
	private static void UnregisterInternal_Injected(ref ManagedSpanWrapper messageId) { }

}

