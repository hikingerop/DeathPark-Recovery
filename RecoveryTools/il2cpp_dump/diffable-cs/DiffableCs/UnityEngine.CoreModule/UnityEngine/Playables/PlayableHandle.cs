namespace UnityEngine.Playables;

[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Runtime/Export/Director/PlayableHandle.bindings.h")]
[NativeHeader("Runtime/Director/Core/HPlayableGraph.h")]
[Token(Token = "0x20002B5")]
[UsedByNativeCode]
public struct PlayableHandle : IEquatable<PlayableHandle>
{
	[Token(Token = "0x4000731")]
	private static readonly PlayableHandle m_Null; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400072F")]
	internal IntPtr m_Handle; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000730")]
	internal uint m_Version; //Field offset: 0x8

	[Token(Token = "0x17000260")]
	public static PlayableHandle Null
	{
		[Address(RVA = "0x1A49890", Offset = "0x1A49890", Length = "0x58")]
		[Token(Token = "0x6000E36")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1A4B16C", Offset = "0x1A4B16C", Length = "0x48")]
	[Token(Token = "0x6000E5B")]
	private static PlayableHandle() { }

	[Address(RVA = "0x1A4A84C", Offset = "0x1A4A84C", Length = "0x200")]
	[Token(Token = "0x6000E40")]
	internal bool CheckInputBounds(int inputIndex, bool acceptAny) { }

	[Address(RVA = "0x1A4A544", Offset = "0x1A4A544", Length = "0x70")]
	[Token(Token = "0x6000E3F")]
	internal bool CheckInputBounds(int inputIndex) { }

	[Address(RVA = "0x1A4A6EC", Offset = "0x1A4A6EC", Length = "0x10")]
	[Token(Token = "0x6000E3E")]
	internal static bool CompareVersion(PlayableHandle lhs, PlayableHandle rhs) { }

	[Address(RVA = "0x1A4A7A8", Offset = "0x1A4A7A8", Length = "0x70")]
	[Token(Token = "0x6000E3C")]
	public override bool Equals(PlayableHandle other) { }

	[Address(RVA = "0x1A4A6FC", Offset = "0x1A4A6FC", Length = "0xAC")]
	[Token(Token = "0x6000E3B")]
	public virtual bool Equals(object p) { }

	[Address(RVA = "0x1A49890", Offset = "0x1A49890", Length = "0x58")]
	[Token(Token = "0x6000E36")]
	public static PlayableHandle get_Null() { }

	[Address(RVA = "0x1A4AD10", Offset = "0x1A4AD10", Length = "0x3C")]
	[FreeFunction("PlayableHandleBindings::GetDuration", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E4C")]
	[VisibleToOtherModules]
	internal double GetDuration() { }

	[Address(RVA = "0x1A4ADDC", Offset = "0x1A4ADDC", Length = "0x8C")]
	[FreeFunction("PlayableHandleBindings::GetGraph", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E4F")]
	[VisibleToOtherModules]
	internal PlayableGraph GetGraph() { }

	[Address(RVA = "0x1A4AE68", Offset = "0x1A4AE68", Length = "0x44")]
	[Token(Token = "0x6000E5C")]
	private static void GetGraph_Injected(ref PlayableHandle _unity_self, out PlayableGraph ret) { }

	[Address(RVA = "0x1A4A818", Offset = "0x1A4A818", Length = "0x34")]
	[Token(Token = "0x6000E3D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A4A38C", Offset = "0x1A4A38C", Length = "0x64")]
	[Token(Token = "0x6000E37")]
	internal Playable GetInput(int inputPort) { }

	[Address(RVA = "0x1A4AA4C", Offset = "0x1A4AA4C", Length = "0x3C")]
	[FreeFunction("PlayableHandleBindings::GetInputCount", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E50")]
	[VisibleToOtherModules]
	internal int GetInputCount() { }

	[Address(RVA = "0x1A4A3F0", Offset = "0x1A4A3F0", Length = "0x9C")]
	[FreeFunction("PlayableHandleBindings::GetInputHandle", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E58")]
	private PlayableHandle GetInputHandle(int index) { }

	[Address(RVA = "0x1A4B118", Offset = "0x1A4B118", Length = "0x54")]
	[Token(Token = "0x6000E5E")]
	private static void GetInputHandle_Injected(ref PlayableHandle _unity_self, int index, out PlayableHandle ret) { }

	[Address(RVA = "0x1A4A608", Offset = "0x1A4A608", Length = "0xA0")]
	[Token(Token = "0x6000E39")]
	internal float GetInputWeight(int inputIndex) { }

	[Address(RVA = "0x1A4A6A8", Offset = "0x1A4A6A8", Length = "0x44")]
	[FreeFunction("PlayableHandleBindings::GetInputWeightFromIndex", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E5A")]
	private float GetInputWeightFromIndex(int index) { }

	[Address(RVA = "0xF461F0", Offset = "0xF461F0", Length = "0xD0")]
	[Token(Token = "0x6000E34")]
	internal T GetObject() { }

	[Address(RVA = "0x1A496D4", Offset = "0x1A496D4", Length = "0x3C")]
	[FreeFunction("PlayableHandleBindings::GetPlayableType", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E42")]
	[VisibleToOtherModules]
	internal Type GetPlayableType() { }

	[Address(RVA = "0x1A4AB08", Offset = "0x1A4AB08", Length = "0x3C")]
	[FreeFunction("PlayableHandleBindings::GetPlayState", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E44")]
	[VisibleToOtherModules]
	internal PlayState GetPlayState() { }

	[Address(RVA = "0x1A4AFDC", Offset = "0x1A4AFDC", Length = "0x3C")]
	[FreeFunction("PlayableHandleBindings::GetPreviousTime", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E53")]
	[VisibleToOtherModules]
	internal double GetPreviousTime() { }

	[Address(RVA = "0x1A4B0DC", Offset = "0x1A4B0DC", Length = "0x3C")]
	[FreeFunction("PlayableHandleBindings::GetScriptInstance", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E57")]
	private object GetScriptInstance() { }

	[Address(RVA = "0x1A4AC08", Offset = "0x1A4AC08", Length = "0x3C")]
	[FreeFunction("PlayableHandleBindings::GetTime", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E48")]
	[VisibleToOtherModules]
	internal double GetTime() { }

	[Address(RVA = "0x1A4B05C", Offset = "0x1A4B05C", Length = "0x3C")]
	[FreeFunction("PlayableHandleBindings::GetTimeWrapMode", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E55")]
	[VisibleToOtherModules]
	internal DirectorWrapMode GetTimeWrapMode() { }

	[Address(RVA = "0x1A4AC90", Offset = "0x1A4AC90", Length = "0x3C")]
	[FreeFunction("PlayableHandleBindings::IsDone", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E4A")]
	[VisibleToOtherModules]
	internal bool IsDone() { }

	[Address(RVA = "0xF462C0", Offset = "0xF462C0", Length = "0xA4")]
	[Token(Token = "0x6000E35")]
	[VisibleToOtherModules]
	internal bool IsPlayableOfType() { }

	[Address(RVA = "0x1A4AA88", Offset = "0x1A4AA88", Length = "0x3C")]
	[Token(Token = "0x6000E41")]
	[VisibleToOtherModules]
	internal bool IsValid() { }

	[Address(RVA = "0x1A497A8", Offset = "0x1A497A8", Length = "0x78")]
	[Token(Token = "0x6000E3A")]
	public static bool op_Equality(PlayableHandle x, PlayableHandle y) { }

	[Address(RVA = "0x1A4AB80", Offset = "0x1A4AB80", Length = "0x3C")]
	[FreeFunction("PlayableHandleBindings::Pause", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E46")]
	[VisibleToOtherModules]
	internal void Pause() { }

	[Address(RVA = "0x1A4AB44", Offset = "0x1A4AB44", Length = "0x3C")]
	[FreeFunction("PlayableHandleBindings::Play", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E45")]
	[VisibleToOtherModules]
	internal void Play() { }

	[Address(RVA = "0x1A4ACCC", Offset = "0x1A4ACCC", Length = "0x44")]
	[FreeFunction("PlayableHandleBindings::SetDone", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E4B")]
	[VisibleToOtherModules]
	internal void SetDone(bool value) { }

	[Address(RVA = "0x1A4AD4C", Offset = "0x1A4AD4C", Length = "0x4C")]
	[FreeFunction("PlayableHandleBindings::SetDuration", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E4D")]
	[VisibleToOtherModules]
	internal void SetDuration(double value) { }

	[Address(RVA = "0x1A4AEAC", Offset = "0x1A4AEAC", Length = "0x44")]
	[FreeFunction("PlayableHandleBindings::SetInputCount", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E51")]
	[VisibleToOtherModules]
	internal void SetInputCount(int value) { }

	[Address(RVA = "0x1A4A48C", Offset = "0x1A4A48C", Length = "0xB8")]
	[Token(Token = "0x6000E38")]
	internal bool SetInputWeight(int inputIndex, float weight) { }

	[Address(RVA = "0x1A4AEF0", Offset = "0x1A4AEF0", Length = "0x98")]
	[FreeFunction("PlayableHandleBindings::SetInputWeight", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E52")]
	[VisibleToOtherModules]
	internal void SetInputWeight(PlayableHandle input, float weight) { }

	[Address(RVA = "0x1A4AF88", Offset = "0x1A4AF88", Length = "0x54")]
	[Token(Token = "0x6000E5D")]
	private static void SetInputWeight_Injected(ref PlayableHandle _unity_self, in PlayableHandle input, float weight) { }

	[Address(RVA = "0x1A4A5B4", Offset = "0x1A4A5B4", Length = "0x54")]
	[FreeFunction("PlayableHandleBindings::SetInputWeightFromIndex", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E59")]
	private void SetInputWeightFromIndex(int index, float weight) { }

	[Address(RVA = "0x1A4AD98", Offset = "0x1A4AD98", Length = "0x44")]
	[FreeFunction("PlayableHandleBindings::SetPropagateSetTime", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E4E")]
	[VisibleToOtherModules]
	internal void SetPropagateSetTime(bool value) { }

	[Address(RVA = "0x1A4AAC4", Offset = "0x1A4AAC4", Length = "0x44")]
	[FreeFunction("PlayableHandleBindings::SetScriptInstance", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E43")]
	[VisibleToOtherModules]
	internal void SetScriptInstance(object scriptInstance) { }

	[Address(RVA = "0x1A4ABBC", Offset = "0x1A4ABBC", Length = "0x4C")]
	[FreeFunction("PlayableHandleBindings::SetSpeed", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E47")]
	[VisibleToOtherModules]
	internal void SetSpeed(double value) { }

	[Address(RVA = "0x1A4AC44", Offset = "0x1A4AC44", Length = "0x4C")]
	[FreeFunction("PlayableHandleBindings::SetTime", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E49")]
	[VisibleToOtherModules]
	internal void SetTime(double value) { }

	[Address(RVA = "0x1A4B098", Offset = "0x1A4B098", Length = "0x44")]
	[FreeFunction("PlayableHandleBindings::SetTimeWrapMode", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E56")]
	[VisibleToOtherModules]
	internal void SetTimeWrapMode(DirectorWrapMode mode) { }

	[Address(RVA = "0x1A4B018", Offset = "0x1A4B018", Length = "0x44")]
	[FreeFunction("PlayableHandleBindings::SetTraversalMode", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E54")]
	[VisibleToOtherModules]
	internal void SetTraversalMode(PlayableTraversalMode mode) { }

}

