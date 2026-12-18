namespace UnityEngine.Playables;

[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Runtime/Director/Core/HPlayableOutput.h")]
[NativeHeader("Runtime/Director/Core/HPlayableGraph.h")]
[NativeHeader("Runtime/Export/Director/PlayableGraph.bindings.h")]
[Token(Token = "0x20002B3")]
[UsedByNativeCode]
public struct PlayableGraph
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000729")]
	internal IntPtr m_Handle; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400072A")]
	internal uint m_Version; //Field offset: 0x8

	[Address(RVA = "0xF46070", Offset = "0xF46070", Length = "0x180")]
	[Token(Token = "0x6000E1F")]
	public bool Connect(U source, int sourceOutputPort, V destination, int destinationInputPort) { }

	[Address(RVA = "0x1A4A2AC", Offset = "0x1A4A2AC", Length = "0x74")]
	[FreeFunction("PlayableGraphBindings::ConnectInternal", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E2D")]
	private bool ConnectInternal(PlayableHandle source, int sourceOutputPort, PlayableHandle destination, int destinationInputPort) { }

	[Address(RVA = "0x1A4A320", Offset = "0x1A4A320", Length = "0x6C")]
	[Token(Token = "0x6000E33")]
	private static bool ConnectInternal_Injected(ref PlayableGraph _unity_self, in PlayableHandle source, int sourceOutputPort, in PlayableHandle destination, int destinationInputPort) { }

	[Address(RVA = "0x1A495BC", Offset = "0x1A495BC", Length = "0x54")]
	[FreeFunction("PlayableGraphBindings::CreatePlayableHandle", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E28")]
	internal PlayableHandle CreatePlayableHandle() { }

	[Address(RVA = "0x1A49F90", Offset = "0x1A49F90", Length = "0x44")]
	[Token(Token = "0x6000E2F")]
	private static void CreatePlayableHandle_Injected(ref PlayableGraph _unity_self, out PlayableHandle ret) { }

	[Address(RVA = "0x1A49FD4", Offset = "0x1A49FD4", Length = "0x164")]
	[FreeFunction("PlayableGraphBindings::CreateScriptOutputInternal", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E29")]
	internal bool CreateScriptOutputInternal(string name, out PlayableOutputHandle handle) { }

	[Address(RVA = "0x1A4A138", Offset = "0x1A4A138", Length = "0x54")]
	[Token(Token = "0x6000E30")]
	private static bool CreateScriptOutputInternal_Injected(ref PlayableGraph _unity_self, ref ManagedSpanWrapper name, out PlayableOutputHandle handle) { }

	[Address(RVA = "0x1A49D84", Offset = "0x1A49D84", Length = "0x4C")]
	[FreeFunction("PlayableGraphBindings::Evaluate", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E23")]
	public void Evaluate(float deltaTime) { }

	[Address(RVA = "0x1A49D44", Offset = "0x1A49D44", Length = "0x40")]
	[Token(Token = "0x6000E20")]
	public void Evaluate() { }

	[Address(RVA = "0x1A4A21C", Offset = "0x1A4A21C", Length = "0x4C")]
	[FreeFunction("PlayableGraphBindings::GetFrameRate", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E2C")]
	internal FrameRate GetFrameRate() { }

	[Address(RVA = "0x1A4A268", Offset = "0x1A4A268", Length = "0x44")]
	[Token(Token = "0x6000E32")]
	private static void GetFrameRate_Injected(ref PlayableGraph _unity_self, out FrameRate ret) { }

	[Address(RVA = "0x1A49E84", Offset = "0x1A49E84", Length = "0x3C")]
	[FreeFunction("PlayableGraphBindings::GetPlayableCount", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E25")]
	public int GetPlayableCount() { }

	[Address(RVA = "0x1A49E48", Offset = "0x1A49E48", Length = "0x3C")]
	[FreeFunction("PlayableGraphBindings::GetResolver", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E24")]
	public IExposedPropertyTable GetResolver() { }

	[Address(RVA = "0x1A49CE4", Offset = "0x1A49CE4", Length = "0x4")]
	[Token(Token = "0x6000E1E")]
	public Playable GetRootPlayable(int index) { }

	[Address(RVA = "0x1A49EC0", Offset = "0x1A49EC0", Length = "0x3C")]
	[FreeFunction("PlayableGraphBindings::GetRootPlayableCount", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E26")]
	public int GetRootPlayableCount() { }

	[Address(RVA = "0x1A49CE8", Offset = "0x1A49CE8", Length = "0x5C")]
	[FreeFunction("PlayableGraphBindings::GetRootPlayableInternal", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E2A")]
	internal PlayableHandle GetRootPlayableInternal(int index) { }

	[Address(RVA = "0x1A4A18C", Offset = "0x1A4A18C", Length = "0x54")]
	[Token(Token = "0x6000E31")]
	private static void GetRootPlayableInternal_Injected(ref PlayableGraph _unity_self, int index, out PlayableHandle ret) { }

	[Address(RVA = "0x1A4A1E0", Offset = "0x1A4A1E0", Length = "0x3C")]
	[FreeFunction("PlayableGraphBindings::IsMatchFrameRateEnabled", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E2B")]
	internal bool IsMatchFrameRateEnabled() { }

	[Address(RVA = "0x1A49E0C", Offset = "0x1A49E0C", Length = "0x3C")]
	[FreeFunction("PlayableGraphBindings::IsPlaying", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E22")]
	public bool IsPlaying() { }

	[Address(RVA = "0x1A49DD0", Offset = "0x1A49DD0", Length = "0x3C")]
	[Token(Token = "0x6000E21")]
	public bool IsValid() { }

	[Address(RVA = "0x1A49EFC", Offset = "0x1A49EFC", Length = "0x50")]
	[FreeFunction("PlayableGraphBindings::SynchronizeEvaluation", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000E27")]
	internal void SynchronizeEvaluation(PlayableGraph playable) { }

	[Address(RVA = "0x1A49F4C", Offset = "0x1A49F4C", Length = "0x44")]
	[Token(Token = "0x6000E2E")]
	private static void SynchronizeEvaluation_Injected(ref PlayableGraph _unity_self, in PlayableGraph playable) { }

}

