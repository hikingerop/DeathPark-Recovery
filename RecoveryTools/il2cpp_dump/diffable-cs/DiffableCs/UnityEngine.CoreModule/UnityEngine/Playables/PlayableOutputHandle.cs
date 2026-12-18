namespace UnityEngine.Playables;

[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Runtime/Export/Director/PlayableOutputHandle.bindings.h")]
[NativeHeader("Runtime/Director/Core/HPlayableOutput.h")]
[Token(Token = "0x20002B8")]
[UsedByNativeCode]
public struct PlayableOutputHandle : IEquatable<PlayableOutputHandle>
{
	[Token(Token = "0x4000736")]
	private static readonly PlayableOutputHandle m_Null; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000734")]
	internal IntPtr m_Handle; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000735")]
	internal uint m_Version; //Field offset: 0x8

	[Token(Token = "0x17000262")]
	public static PlayableOutputHandle Null
	{
		[Address(RVA = "0x1A4B348", Offset = "0x1A4B348", Length = "0x58")]
		[Token(Token = "0x6000E6D")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1A4BA34", Offset = "0x1A4BA34", Length = "0x48")]
	[Token(Token = "0x6000E7E")]
	private static PlayableOutputHandle() { }

	[Address(RVA = "0x1A4B9F0", Offset = "0x1A4B9F0", Length = "0x44")]
	[FreeFunction("PlayableOutputHandleBindings::AddNotificationReceiver", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E7D")]
	internal void AddNotificationReceiver(INotificationReceiver receiver) { }

	[Address(RVA = "0x1A4B3D4", Offset = "0x1A4B3D4", Length = "0x10")]
	[Token(Token = "0x6000E73")]
	internal static bool CompareVersion(PlayableOutputHandle lhs, PlayableOutputHandle rhs) { }

	[Address(RVA = "0x1A4B3E4", Offset = "0x1A4B3E4", Length = "0xAC")]
	[Token(Token = "0x6000E71")]
	public virtual bool Equals(object p) { }

	[Address(RVA = "0x1A4B490", Offset = "0x1A4B490", Length = "0x70")]
	[Token(Token = "0x6000E72")]
	public override bool Equals(PlayableOutputHandle other) { }

	[Address(RVA = "0x1A4B348", Offset = "0x1A4B348", Length = "0x58")]
	[Token(Token = "0x6000E6D")]
	public static PlayableOutputHandle get_Null() { }

	[Address(RVA = "0x1A4B3A0", Offset = "0x1A4B3A0", Length = "0x34")]
	[Token(Token = "0x6000E6F")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A4B53C", Offset = "0x1A4B53C", Length = "0x3C")]
	[FreeFunction("PlayableOutputHandleBindings::GetPlayableOutputType", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E75")]
	internal Type GetPlayableOutputType() { }

	[Address(RVA = "0x1A4B86C", Offset = "0x1A4B86C", Length = "0x3C")]
	[FreeFunction("PlayableOutputHandleBindings::GetSourceOutputPort", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E7A")]
	internal int GetSourceOutputPort() { }

	[Address(RVA = "0x1A4B6B0", Offset = "0x1A4B6B0", Length = "0x8C")]
	[FreeFunction("PlayableOutputHandleBindings::GetSourcePlayable", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E78")]
	internal PlayableHandle GetSourcePlayable() { }

	[Address(RVA = "0x1A4B73C", Offset = "0x1A4B73C", Length = "0x44")]
	[Token(Token = "0x6000E80")]
	private static void GetSourcePlayable_Injected(ref PlayableOutputHandle _unity_self, out PlayableHandle ret) { }

	[Address(RVA = "0xF46DC4", Offset = "0xF46DC4", Length = "0xA4")]
	[Token(Token = "0x6000E6E")]
	[VisibleToOtherModules]
	internal bool IsPlayableOutputOfType() { }

	[Address(RVA = "0x1A4B500", Offset = "0x1A4B500", Length = "0x3C")]
	[Token(Token = "0x6000E74")]
	[VisibleToOtherModules]
	internal bool IsValid() { }

	[Address(RVA = "0x1A4B260", Offset = "0x1A4B260", Length = "0x78")]
	[Token(Token = "0x6000E70")]
	public static bool op_Equality(PlayableOutputHandle lhs, PlayableOutputHandle rhs) { }

	[Address(RVA = "0x1A4B8F4", Offset = "0x1A4B8F4", Length = "0xA0")]
	[FreeFunction("PlayableOutputHandleBindings::PushNotification", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E7C")]
	internal void PushNotification(PlayableHandle origin, INotification notification, object context) { }

	[Address(RVA = "0x1A4B994", Offset = "0x1A4B994", Length = "0x5C")]
	[Token(Token = "0x6000E82")]
	private static void PushNotification_Injected(ref PlayableOutputHandle _unity_self, in PlayableHandle origin, INotification notification, object context) { }

	[Address(RVA = "0x1A4B578", Offset = "0x1A4B578", Length = "0xB0")]
	[FreeFunction("PlayableOutputHandleBindings::SetReferenceObject", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E76")]
	internal void SetReferenceObject(object target) { }

	[Address(RVA = "0x1A4B628", Offset = "0x1A4B628", Length = "0x44")]
	[Token(Token = "0x6000E7F")]
	private static void SetReferenceObject_Injected(ref PlayableOutputHandle _unity_self, IntPtr target) { }

	[Address(RVA = "0x1A4B780", Offset = "0x1A4B780", Length = "0x98")]
	[FreeFunction("PlayableOutputHandleBindings::SetSourcePlayable", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E79")]
	internal void SetSourcePlayable(PlayableHandle target, int port) { }

	[Address(RVA = "0x1A4B818", Offset = "0x1A4B818", Length = "0x54")]
	[Token(Token = "0x6000E81")]
	private static void SetSourcePlayable_Injected(ref PlayableOutputHandle _unity_self, in PlayableHandle target, int port) { }

	[Address(RVA = "0x1A4B66C", Offset = "0x1A4B66C", Length = "0x44")]
	[FreeFunction("PlayableOutputHandleBindings::SetUserData", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E77")]
	internal void SetUserData(object target) { }

	[Address(RVA = "0x1A4B8A8", Offset = "0x1A4B8A8", Length = "0x4C")]
	[FreeFunction("PlayableOutputHandleBindings::SetWeight", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E7B")]
	internal void SetWeight(float weight) { }

}

