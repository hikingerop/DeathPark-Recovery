namespace UnityEngine.Playables;

[NativeHeader("Runtime/Director/Core/HPlayableOutput.h")]
[NativeHeader("Modules/Director/ScriptBindings/DataPlayableOutput.bindings.h")]
[NativeHeader("Modules/Director/ScriptBindings/DataPlayableOutputExtensions.bindings.h")]
[NativeHeader("Modules/Director/DataPlayableOutput.h")]
[NativeHeader("Runtime/Director/Core/HPlayableGraph.h")]
[RequiredByNativeCode]
[StaticAccessor("DataPlayableOutputBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000002")]
internal struct DataPlayableOutput : IPlayableOutput
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000001")]
	private PlayableOutputHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x1A71138", Offset = "0x1A71138", Length = "0xF0")]
	[Token(Token = "0x6000001")]
	internal DataPlayableOutput(PlayableOutputHandle handle) { }

	[Address(RVA = "0x1A71228", Offset = "0x1A71228", Length = "0xC")]
	[Token(Token = "0x6000002")]
	public override PlayableOutputHandle GetHandle() { }

	[Address(RVA = "0x1A71234", Offset = "0x1A71234", Length = "0x180")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000003")]
	private static void Internal_CallOnPlayerChanged(PlayableOutputHandle handle, object previousPlayer, object currentPlayer) { }

}

