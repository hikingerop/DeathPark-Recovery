namespace UnityEngine.Experimental.Playables;

[NativeHeader("Runtime/Camera//Director/CameraPlayable.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Runtime/Export/Director/CameraPlayable.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("CameraPlayableBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x200037E")]
public struct CameraPlayable : IPlayable, IEquatable<CameraPlayable>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000BD2")]
	private PlayableHandle m_Handle; //Field offset: 0x0

	[Address(RVA = "0x1A6F868", Offset = "0x1A6F868", Length = "0x78")]
	[Token(Token = "0x60012DB")]
	public override bool Equals(CameraPlayable other) { }

	[Address(RVA = "0x1A6F85C", Offset = "0x1A6F85C", Length = "0xC")]
	[Token(Token = "0x60012DA")]
	public override PlayableHandle GetHandle() { }

}

