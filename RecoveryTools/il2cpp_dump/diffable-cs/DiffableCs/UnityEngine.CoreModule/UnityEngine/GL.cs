namespace UnityEngine;

[NativeHeader("Runtime/Camera/CameraUtil.h")]
[NativeHeader("Runtime/Camera/Camera.h")]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/GfxDevice/GfxDevice.h")]
[StaticAccessor("GetGfxDevice()", StaticAccessorType::Dot (0))]
[Token(Token = "0x20000BF")]
public sealed class GL
{

	[Token(Token = "0x170000B2")]
	public static Matrix4x4 modelview
	{
		[Address(RVA = "0x1A03870", Offset = "0x1A03870", Length = "0x4C")]
		[Token(Token = "0x60003A2")]
		 set { } //Length: 76
	}

	[Address(RVA = "0x1A03B2C", Offset = "0x1A03B2C", Length = "0x3C")]
	[FreeFunction("GLBegin", ThrowsException = True)]
	[Token(Token = "0x60003AA")]
	public static void Begin(int mode) { }

	[Address(RVA = "0x1A03C64", Offset = "0x1A03C64", Length = "0x8")]
	[Token(Token = "0x60003AE")]
	public static void Clear(bool clearDepth, bool clearColor, Color backgroundColor) { }

	[Address(RVA = "0x1A03C60", Offset = "0x1A03C60", Length = "0x4")]
	[Token(Token = "0x60003AD")]
	public static void Clear(bool clearDepth, bool clearColor, Color backgroundColor, float depth) { }

	[Address(RVA = "0x1A037A0", Offset = "0x1A037A0", Length = "0x58")]
	[Token(Token = "0x60003A0")]
	public static void Color(Color c) { }

	[Address(RVA = "0x1A03B68", Offset = "0x1A03B68", Length = "0x28")]
	[FreeFunction("GLEnd")]
	[Token(Token = "0x60003AB")]
	public static void End() { }

	[Address(RVA = "0x1A039AC", Offset = "0x1A039AC", Length = "0x7C")]
	[FreeFunction("GLGetGPUProjectionMatrix")]
	[Token(Token = "0x60003A7")]
	public static Matrix4x4 GetGPUProjectionMatrix(Matrix4x4 proj, bool renderIntoTexture) { }

	[Address(RVA = "0x1A03A28", Offset = "0x1A03A28", Length = "0x54")]
	[Token(Token = "0x60003B2")]
	private static void GetGPUProjectionMatrix_Injected(in Matrix4x4 proj, bool renderIntoTexture, out Matrix4x4 ret) { }

	[Address(RVA = "0x1A03B90", Offset = "0x1A03B90", Length = "0x6C")]
	[FreeFunction]
	[Token(Token = "0x60003AC")]
	private static void GLClear(bool clearDepth, bool clearColor, Color backgroundColor, float depth) { }

	[Address(RVA = "0x1A03BFC", Offset = "0x1A03BFC", Length = "0x64")]
	[Token(Token = "0x60003B3")]
	private static void GLClear_Injected(bool clearDepth, bool clearColor, in Color backgroundColor, float depth) { }

	[Address(RVA = "0x1A03A7C", Offset = "0x1A03A7C", Length = "0x58")]
	[FreeFunction]
	[Token(Token = "0x60003A8")]
	private static void GLLoadPixelMatrixScript(float left, float right, float bottom, float top) { }

	[Address(RVA = "0x1A03748", Offset = "0x1A03748", Length = "0x58")]
	[NativeName("ImmediateColor")]
	[Token(Token = "0x600039F")]
	private static void ImmediateColor(float r, float g, float b, float a) { }

	[Address(RVA = "0x1A0390C", Offset = "0x1A0390C", Length = "0x28")]
	[FreeFunction("GLLoadOrthoScript")]
	[Token(Token = "0x60003A5")]
	public static void LoadOrtho() { }

	[Address(RVA = "0x1A03AD4", Offset = "0x1A03AD4", Length = "0x58")]
	[Token(Token = "0x60003A9")]
	public static void LoadPixelMatrix(float left, float right, float bottom, float top) { }

	[Address(RVA = "0x1A03934", Offset = "0x1A03934", Length = "0x3C")]
	[FreeFunction("GLLoadProjectionMatrixScript")]
	[Token(Token = "0x60003A6")]
	public static void LoadProjectionMatrix(Matrix4x4 mat) { }

	[Address(RVA = "0x1A03970", Offset = "0x1A03970", Length = "0x3C")]
	[Token(Token = "0x60003B1")]
	private static void LoadProjectionMatrix_Injected(in Matrix4x4 mat) { }

	[Address(RVA = "0x1A038E4", Offset = "0x1A038E4", Length = "0x28")]
	[FreeFunction("GLPopMatrixScript")]
	[Token(Token = "0x60003A4")]
	public static void PopMatrix() { }

	[Address(RVA = "0x1A038BC", Offset = "0x1A038BC", Length = "0x28")]
	[FreeFunction("GLPushMatrixScript")]
	[Token(Token = "0x60003A3")]
	public static void PushMatrix() { }

	[Address(RVA = "0x1A03870", Offset = "0x1A03870", Length = "0x4C")]
	[Token(Token = "0x60003A2")]
	public static void set_modelview(Matrix4x4 value) { }

	[Address(RVA = "0x1A037F8", Offset = "0x1A037F8", Length = "0x3C")]
	[Token(Token = "0x60003A1")]
	private static void SetViewMatrix(Matrix4x4 m) { }

	[Address(RVA = "0x1A03834", Offset = "0x1A03834", Length = "0x3C")]
	[Token(Token = "0x60003B0")]
	private static void SetViewMatrix_Injected(in Matrix4x4 m) { }

	[Address(RVA = "0x1A03704", Offset = "0x1A03704", Length = "0x44")]
	[Token(Token = "0x600039E")]
	public static void TexCoord2(float x, float y) { }

	[Address(RVA = "0x1A036B4", Offset = "0x1A036B4", Length = "0x50")]
	[NativeName("ImmediateTexCoordAll")]
	[Token(Token = "0x600039D")]
	public static void TexCoord3(float x, float y, float z) { }

	[Address(RVA = "0x1A03664", Offset = "0x1A03664", Length = "0x50")]
	[NativeName("ImmediateVertex")]
	[Token(Token = "0x600039C")]
	public static void Vertex3(float x, float y, float z) { }

	[Address(RVA = "0x1A03C6C", Offset = "0x1A03C6C", Length = "0x44")]
	[FreeFunction("SetGLViewport")]
	[Token(Token = "0x60003AF")]
	public static void Viewport(Rect pixelRect) { }

	[Address(RVA = "0x1A03CB0", Offset = "0x1A03CB0", Length = "0x3C")]
	[Token(Token = "0x60003B4")]
	private static void Viewport_Injected(in Rect pixelRect) { }

}

