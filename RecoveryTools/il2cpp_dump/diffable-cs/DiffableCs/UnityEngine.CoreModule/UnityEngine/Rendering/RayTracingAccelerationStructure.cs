namespace UnityEngine.Rendering;

[MovedFrom("UnityEngine.Experimental.Rendering")]
[Token(Token = "0x20002FA")]
public sealed class RayTracingAccelerationStructure : IDisposable
{
	[Token(Token = "0x20002FC")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A4F710", Offset = "0x1A4F710", Length = "0x14")]
		[Token(Token = "0x6000F25")]
		public static IntPtr ConvertToNative(RayTracingAccelerationStructure rayTracingAccelerationStructure) { }

	}

	[Token(Token = "0x20002FB")]
	internal struct BuildSettings
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008A8")]
		private RayTracingAccelerationStructureBuildFlags <buildFlags>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40008A9")]
		private Vector3 <relativeOrigin>k__BackingField; //Field offset: 0x4

		[Token(Token = "0x17000289")]
		public RayTracingAccelerationStructureBuildFlags buildFlags
		{
			[Address(RVA = "0x1A4F6A0", Offset = "0x1A4F6A0", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000F22")]
			 set { } //Length: 8
		}

		[Token(Token = "0x1700028A")]
		public Vector3 relativeOrigin
		{
			[Address(RVA = "0x1A4F6A8", Offset = "0x1A4F6A8", Length = "0xC")]
			[CompilerGenerated]
			[Token(Token = "0x6000F23")]
			 set { } //Length: 12
		}

		[Address(RVA = "0x1A4F6B4", Offset = "0x1A4F6B4", Length = "0x5C")]
		[Token(Token = "0x6000F24")]
		public BuildSettings() { }

		[Address(RVA = "0x1A4F6A0", Offset = "0x1A4F6A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F22")]
		public void set_buildFlags(RayTracingAccelerationStructureBuildFlags value) { }

		[Address(RVA = "0x1A4F6A8", Offset = "0x1A4F6A8", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F23")]
		public void set_relativeOrigin(Vector3 value) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008A7")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Address(RVA = "0x1A4F61C", Offset = "0x1A4F61C", Length = "0x48")]
	[FreeFunction("RayTracingAccelerationStructure_Bindings::Destroy")]
	[Token(Token = "0x6000F20")]
	private static void Destroy(RayTracingAccelerationStructure accelStruct) { }

	[Address(RVA = "0x1A4F664", Offset = "0x1A4F664", Length = "0x3C")]
	[Token(Token = "0x6000F21")]
	private static void Destroy_Injected(IntPtr accelStruct) { }

	[Address(RVA = "0x1A4F528", Offset = "0x1A4F528", Length = "0x9C")]
	[Token(Token = "0x6000F1E")]
	public override void Dispose() { }

	[Address(RVA = "0x1A4F5C4", Offset = "0x1A4F5C4", Length = "0x58")]
	[Token(Token = "0x6000F1F")]
	private void Dispose(bool disposing) { }

}

