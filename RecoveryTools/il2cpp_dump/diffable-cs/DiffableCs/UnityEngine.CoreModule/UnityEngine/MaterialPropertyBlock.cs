namespace UnityEngine;

[NativeHeader("Runtime/Math/SphericalHarmonicsL2.h")]
[NativeHeader("Runtime/Shaders/ShaderPropertySheet.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[Token(Token = "0x20000CE")]
public sealed class MaterialPropertyBlock
{
	[Token(Token = "0x20000CF")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A06290", Offset = "0x1A06290", Length = "0x14")]
		[Token(Token = "0x600041E")]
		public static IntPtr ConvertToNative(MaterialPropertyBlock materialPropertyBlock) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000259")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Address(RVA = "0x1A05E24", Offset = "0x1A05E24", Length = "0x44")]
	[Token(Token = "0x60003FE")]
	public MaterialPropertyBlock() { }

	[Address(RVA = "0x1A05C08", Offset = "0x1A05C08", Length = "0x58")]
	[ThreadSafe]
	[Token(Token = "0x60003FA")]
	private void Clear(bool keepMemory) { }

	[Address(RVA = "0x1A05CA4", Offset = "0x1A05CA4", Length = "0x8")]
	[Token(Token = "0x60003FB")]
	public void Clear() { }

	[Address(RVA = "0x1A05C60", Offset = "0x1A05C60", Length = "0x44")]
	[Token(Token = "0x600041D")]
	private static void Clear_Injected(IntPtr _unity_self, bool keepMemory) { }

	[Address(RVA = "0x1A05BA4", Offset = "0x1A05BA4", Length = "0x28")]
	[NativeMethod(Name = "MaterialPropertyBlockScripting::Create", IsFreeFunction = True)]
	[Token(Token = "0x60003F8")]
	private static IntPtr CreateImpl() { }

	[Address(RVA = "0x1A05BCC", Offset = "0x1A05BCC", Length = "0x3C")]
	[NativeMethod(Name = "MaterialPropertyBlockScripting::Destroy", IsFreeFunction = True, IsThreadSafe = True)]
	[Token(Token = "0x60003F9")]
	private static void DestroyImpl(IntPtr mpb) { }

	[Address(RVA = "0x1A05EEC", Offset = "0x1A05EEC", Length = "0x94")]
	[Token(Token = "0x6000400")]
	private void Dispose() { }

	[Address(RVA = "0x1A05E68", Offset = "0x1A05E68", Length = "0x84")]
	[Token(Token = "0x60003FF")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A06194", Offset = "0x1A06194", Length = "0x30")]
	[Token(Token = "0x6000409")]
	public void SetBuffer(string name, ComputeBuffer value) { }

	[Address(RVA = "0x1A061C4", Offset = "0x1A061C4", Length = "0x4")]
	[Token(Token = "0x600040A")]
	public void SetBuffer(int nameID, ComputeBuffer value) { }

	[Address(RVA = "0x1A0571C", Offset = "0x1A0571C", Length = "0x70")]
	[NativeName("SetBufferFromScript")]
	[ThreadSafe]
	[Token(Token = "0x60003F4")]
	private void SetBufferImpl(int name, ComputeBuffer value) { }

	[Address(RVA = "0x1A0578C", Offset = "0x1A0578C", Length = "0x54")]
	[Token(Token = "0x6000419")]
	private static void SetBufferImpl_Injected(IntPtr _unity_self, int name, IntPtr value) { }

	[Address(RVA = "0x1A06164", Offset = "0x1A06164", Length = "0x4")]
	[Token(Token = "0x6000407")]
	public void SetColor(int nameID, Color value) { }

	[Address(RVA = "0x1A05314", Offset = "0x1A05314", Length = "0x70")]
	[NativeName("SetColorFromScript")]
	[ThreadSafe]
	[Token(Token = "0x60003F0")]
	private void SetColorImpl(int name, Color value) { }

	[Address(RVA = "0x1A05384", Offset = "0x1A05384", Length = "0x54")]
	[Token(Token = "0x6000415")]
	private static void SetColorImpl_Injected(IntPtr _unity_self, int name, in Color value) { }

	[Address(RVA = "0x1A06200", Offset = "0x1A06200", Length = "0x4")]
	[Token(Token = "0x600040E")]
	public void SetConstantBuffer(int nameID, ComputeBuffer value, int offset, int size) { }

	[Address(RVA = "0x1A057E0", Offset = "0x1A057E0", Length = "0x88")]
	[NativeName("SetConstantBufferFromScript")]
	[ThreadSafe]
	[Token(Token = "0x60003F5")]
	private void SetConstantBufferImpl(int name, ComputeBuffer value, int offset, int size) { }

	[Address(RVA = "0x1A05868", Offset = "0x1A05868", Length = "0x6C")]
	[Token(Token = "0x600041A")]
	private static void SetConstantBufferImpl_Injected(IntPtr _unity_self, int name, IntPtr value, int offset, int size) { }

	[Address(RVA = "0x1A06128", Offset = "0x1A06128", Length = "0x30")]
	[Token(Token = "0x6000403")]
	public void SetFloat(string name, float value) { }

	[Address(RVA = "0x1A06158", Offset = "0x1A06158", Length = "0x4")]
	[Token(Token = "0x6000404")]
	public void SetFloat(int nameID, float value) { }

	[Address(RVA = "0x1A06204", Offset = "0x1A06204", Length = "0x3C")]
	[Token(Token = "0x600040F")]
	public void SetFloatArray(string name, Single[] values) { }

	[Address(RVA = "0x1A05CAC", Offset = "0x1A05CAC", Length = "0xBC")]
	[Token(Token = "0x60003FC")]
	private void SetFloatArray(int name, Single[] values, int count) { }

	[Address(RVA = "0x1A058D4", Offset = "0x1A058D4", Length = "0x10C")]
	[NativeName("SetFloatArrayFromScript")]
	[ThreadSafe]
	[Token(Token = "0x60003F6")]
	private void SetFloatArrayImpl(int name, Single[] values, int count) { }

	[Address(RVA = "0x1A059E0", Offset = "0x1A059E0", Length = "0x5C")]
	[Token(Token = "0x600041B")]
	private static void SetFloatArrayImpl_Injected(IntPtr _unity_self, int name, ref ManagedSpanWrapper values, int count) { }

	[Address(RVA = "0x1A05194", Offset = "0x1A05194", Length = "0x68")]
	[NativeName("SetFloatFromScript")]
	[ThreadSafe]
	[Token(Token = "0x60003EE")]
	private void SetFloatImpl(int name, float value) { }

	[Address(RVA = "0x1A051FC", Offset = "0x1A051FC", Length = "0x54")]
	[Token(Token = "0x6000413")]
	private static void SetFloatImpl_Injected(IntPtr _unity_self, int name, float value) { }

	[Address(RVA = "0x1A05F80", Offset = "0x1A05F80", Length = "0x30")]
	[Token(Token = "0x6000401")]
	public void SetInt(string name, int value) { }

	[Address(RVA = "0x1A06120", Offset = "0x1A06120", Length = "0x8")]
	[Token(Token = "0x6000402")]
	public void SetInt(int nameID, int value) { }

	[Address(RVA = "0x1A0615C", Offset = "0x1A0615C", Length = "0x4")]
	[Token(Token = "0x6000405")]
	public void SetInteger(int nameID, int value) { }

	[Address(RVA = "0x1A050D8", Offset = "0x1A050D8", Length = "0x68")]
	[NativeName("SetIntFromScript")]
	[ThreadSafe]
	[Token(Token = "0x60003ED")]
	private void SetIntImpl(int name, int value) { }

	[Address(RVA = "0x1A05140", Offset = "0x1A05140", Length = "0x54")]
	[Token(Token = "0x6000412")]
	private static void SetIntImpl_Injected(IntPtr _unity_self, int name, int value) { }

	[Address(RVA = "0x1A06168", Offset = "0x1A06168", Length = "0x2C")]
	[Token(Token = "0x6000408")]
	public void SetMatrix(int nameID, Matrix4x4 value) { }

	[Address(RVA = "0x1A053D8", Offset = "0x1A053D8", Length = "0x68")]
	[NativeName("SetMatrixFromScript")]
	[ThreadSafe]
	[Token(Token = "0x60003F1")]
	private void SetMatrixImpl(int name, Matrix4x4 value) { }

	[Address(RVA = "0x1A05440", Offset = "0x1A05440", Length = "0x54")]
	[Token(Token = "0x6000416")]
	private static void SetMatrixImpl_Injected(IntPtr _unity_self, int name, in Matrix4x4 value) { }

	[Address(RVA = "0x1A055D0", Offset = "0x1A055D0", Length = "0xF0")]
	[NativeName("SetRenderTextureFromScript")]
	[ThreadSafe]
	[Token(Token = "0x60003F3")]
	private void SetRenderTextureImpl(int name, RenderTexture value, RenderTextureSubElement element) { }

	[Address(RVA = "0x1A056C0", Offset = "0x1A056C0", Length = "0x5C")]
	[Token(Token = "0x6000418")]
	private static void SetRenderTextureImpl_Injected(IntPtr _unity_self, int name, IntPtr value, RenderTextureSubElement element) { }

	[Address(RVA = "0x1A061C8", Offset = "0x1A061C8", Length = "0x30")]
	[Token(Token = "0x600040B")]
	public void SetTexture(string name, Texture value) { }

	[Address(RVA = "0x1A061F8", Offset = "0x1A061F8", Length = "0x4")]
	[Token(Token = "0x600040C")]
	public void SetTexture(int nameID, Texture value) { }

	[Address(RVA = "0x1A061FC", Offset = "0x1A061FC", Length = "0x4")]
	[Token(Token = "0x600040D")]
	public void SetTexture(int nameID, RenderTexture value, RenderTextureSubElement element) { }

	[Address(RVA = "0x1A05494", Offset = "0x1A05494", Length = "0xE8")]
	[NativeName("SetTextureFromScript")]
	[ThreadSafe]
	[Token(Token = "0x60003F2")]
	private void SetTextureImpl(int name, Texture value) { }

	[Address(RVA = "0x1A0557C", Offset = "0x1A0557C", Length = "0x54")]
	[Token(Token = "0x6000417")]
	private static void SetTextureImpl_Injected(IntPtr _unity_self, int name, IntPtr value) { }

	[Address(RVA = "0x1A06160", Offset = "0x1A06160", Length = "0x4")]
	[Token(Token = "0x6000406")]
	public void SetVector(int nameID, Vector4 value) { }

	[Address(RVA = "0x1A0627C", Offset = "0x1A0627C", Length = "0x14")]
	[Token(Token = "0x6000411")]
	public void SetVectorArray(int nameID, Vector4[] values) { }

	[Address(RVA = "0x1A06240", Offset = "0x1A06240", Length = "0x3C")]
	[Token(Token = "0x6000410")]
	public void SetVectorArray(string name, Vector4[] values) { }

	[Address(RVA = "0x1A05D68", Offset = "0x1A05D68", Length = "0xBC")]
	[Token(Token = "0x60003FD")]
	private void SetVectorArray(int name, Vector4[] values, int count) { }

	[Address(RVA = "0x1A05A3C", Offset = "0x1A05A3C", Length = "0x10C")]
	[NativeName("SetVectorArrayFromScript")]
	[ThreadSafe]
	[Token(Token = "0x60003F7")]
	private void SetVectorArrayImpl(int name, Vector4[] values, int count) { }

	[Address(RVA = "0x1A05B48", Offset = "0x1A05B48", Length = "0x5C")]
	[Token(Token = "0x600041C")]
	private static void SetVectorArrayImpl_Injected(IntPtr _unity_self, int name, ref ManagedSpanWrapper values, int count) { }

	[Address(RVA = "0x1A05250", Offset = "0x1A05250", Length = "0x70")]
	[NativeName("SetVectorFromScript")]
	[ThreadSafe]
	[Token(Token = "0x60003EF")]
	private void SetVectorImpl(int name, Vector4 value) { }

	[Address(RVA = "0x1A052C0", Offset = "0x1A052C0", Length = "0x54")]
	[Token(Token = "0x6000414")]
	private static void SetVectorImpl_Injected(IntPtr _unity_self, int name, in Vector4 value) { }

}

