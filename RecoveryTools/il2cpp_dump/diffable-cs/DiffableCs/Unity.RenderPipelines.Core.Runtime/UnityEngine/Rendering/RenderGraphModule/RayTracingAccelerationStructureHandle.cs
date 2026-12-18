namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("RayTracingAccelerationStructure ({handle.index})")]
[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x2000257")]
public struct RayTracingAccelerationStructureHandle
{
	[Token(Token = "0x4000A7C")]
	private static RayTracingAccelerationStructureHandle s_NullHandle; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A7D")]
	internal ResourceHandle handle; //Field offset: 0x0

	[Token(Token = "0x1700021D")]
	public static RayTracingAccelerationStructureHandle nullHandle
	{
		[Address(RVA = "0x19718F0", Offset = "0x19718F0", Length = "0x5C")]
		[Token(Token = "0x6001075")]
		 get { } //Length: 92
	}

	[Address(RVA = "0x1971C90", Offset = "0x1971C90", Length = "0x4")]
	[Token(Token = "0x6001079")]
	private static RayTracingAccelerationStructureHandle() { }

	[Address(RVA = "0x197194C", Offset = "0x197194C", Length = "0x40")]
	[Token(Token = "0x6001076")]
	internal RayTracingAccelerationStructureHandle(int handle) { }

	[Address(RVA = "0x19718F0", Offset = "0x19718F0", Length = "0x5C")]
	[Token(Token = "0x6001075")]
	public static RayTracingAccelerationStructureHandle get_nullHandle() { }

	[Address(RVA = "0x1971B20", Offset = "0x1971B20", Length = "0xD0")]
	[Token(Token = "0x6001078")]
	public bool IsValid() { }

	[Address(RVA = "0x1971A40", Offset = "0x1971A40", Length = "0xE0")]
	[Token(Token = "0x6001077")]
	public static RayTracingAccelerationStructure op_Implicit(RayTracingAccelerationStructureHandle handle) { }

}

