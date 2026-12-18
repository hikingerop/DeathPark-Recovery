namespace UnityEngine;

[NativeHeader("Runtime/GameCode/AsyncInstantiate/AsyncInstantiateOperation.h")]
[RequiredByNativeCode]
[Token(Token = "0x200014C")]
public class AsyncInstantiateOperation : AsyncOperation
{
	[Token(Token = "0x4000582")]
	internal static CancellationTokenSource s_GlobalCancellation; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000583")]
	internal Object[] m_Result; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000584")]
	private CancellationToken m_CancellationToken; //Field offset: 0x28

	[Address(RVA = "0x1A2B9DC", Offset = "0x1A2B9DC", Length = "0x70")]
	[Token(Token = "0x6000997")]
	private static AsyncInstantiateOperation() { }

	[Address(RVA = "0x1A2B980", Offset = "0x1A2B980", Length = "0x5C")]
	[Token(Token = "0x6000996")]
	internal override Object[] CreateResultArray(int size) { }

	[Address(RVA = "0x1A2B928", Offset = "0x1A2B928", Length = "0x58")]
	[RequiredByNativeCode(GenerateProxy = True)]
	[Token(Token = "0x6000995")]
	private bool IsCancellationRequested() { }

}

