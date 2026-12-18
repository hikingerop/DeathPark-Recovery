namespace UnityEngine;

[NativeHeader("Runtime/Shaders/GpuPrograms/ShaderVariantCollection.h")]
[NativeHeader("Runtime/Shaders/ShaderNameRegistry.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/Shader.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Misc/ResourceManager.h")]
[NativeHeader("Runtime/Shaders/Keywords/KeywordSpaceScriptBindings.h")]
[Token(Token = "0x20000D2")]
public sealed class Shader : object
{

	[Token(Token = "0x170000DD")]
	public static string globalRenderPipeline
	{
		[Address(RVA = "0x1A075A0", Offset = "0x1A075A0", Length = "0x168")]
		[Token(Token = "0x600045D")]
		 set { } //Length: 360
	}

	[Token(Token = "0x170000DC")]
	public bool isSupported
	{
		[Address(RVA = "0x1A074EC", Offset = "0x1A074EC", Length = "0x78")]
		[NativeMethod("IsSupported")]
		[Token(Token = "0x600045C")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000DE")]
	public LocalKeywordSpace keywordSpace
	{
		[Address(RVA = "0x1A07744", Offset = "0x1A07744", Length = "0x88")]
		[Token(Token = "0x600045E")]
		 get { } //Length: 136
	}

	[Address(RVA = "0x1A07F04", Offset = "0x1A07F04", Length = "0x58")]
	[Token(Token = "0x6000467")]
	private Shader() { }

	[Address(RVA = "0x1A079B4", Offset = "0x1A079B4", Length = "0x168")]
	[FreeFunction("ShaderScripting::DisableKeyword")]
	[Token(Token = "0x6000460")]
	public static void DisableKeyword(string keyword) { }

	[Address(RVA = "0x1A07B1C", Offset = "0x1A07B1C", Length = "0x3C")]
	[Token(Token = "0x600046C")]
	private static void DisableKeyword_Injected(ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A07810", Offset = "0x1A07810", Length = "0x168")]
	[FreeFunction("ShaderScripting::EnableKeyword")]
	[Token(Token = "0x600045F")]
	public static void EnableKeyword(string keyword) { }

	[Address(RVA = "0x1A07978", Offset = "0x1A07978", Length = "0x3C")]
	[Token(Token = "0x600046B")]
	private static void EnableKeyword_Injected(ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A07480", Offset = "0x1A07480", Length = "0x6C")]
	[Token(Token = "0x600045B")]
	public static Shader Find(string name) { }

	[Address(RVA = "0x1A074EC", Offset = "0x1A074EC", Length = "0x78")]
	[NativeMethod("IsSupported")]
	[Token(Token = "0x600045C")]
	public bool get_isSupported() { }

	[Address(RVA = "0x1A07564", Offset = "0x1A07564", Length = "0x3C")]
	[Token(Token = "0x6000468")]
	private static bool get_isSupported_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A07744", Offset = "0x1A07744", Length = "0x88")]
	[Token(Token = "0x600045E")]
	public LocalKeywordSpace get_keywordSpace() { }

	[Address(RVA = "0x1A077CC", Offset = "0x1A077CC", Length = "0x44")]
	[Token(Token = "0x600046A")]
	private static void get_keywordSpace_Injected(IntPtr _unity_self, out LocalKeywordSpace ret) { }

	[Address(RVA = "0x1A05FB0", Offset = "0x1A05FB0", Length = "0x170")]
	[FreeFunction(Name = "ShaderScripting::PropertyToID", IsThreadSafe = True)]
	[Token(Token = "0x6000462")]
	public static int PropertyToID(string name) { }

	[Address(RVA = "0x1A07D04", Offset = "0x1A07D04", Length = "0x3C")]
	[Token(Token = "0x600046E")]
	private static int PropertyToID_Injected(ref ManagedSpanWrapper name) { }

	[Address(RVA = "0x1A075A0", Offset = "0x1A075A0", Length = "0x168")]
	[Token(Token = "0x600045D")]
	public static void set_globalRenderPipeline(string value) { }

	[Address(RVA = "0x1A07708", Offset = "0x1A07708", Length = "0x3C")]
	[Token(Token = "0x6000469")]
	private static void set_globalRenderPipeline_Injected(ref ManagedSpanWrapper value) { }

	[Address(RVA = "0x1A07E9C", Offset = "0x1A07E9C", Length = "0x68")]
	[Token(Token = "0x6000466")]
	public static void SetGlobalConstantBuffer(int nameID, ComputeBuffer value, int offset, int size) { }

	[Address(RVA = "0x1A07D8C", Offset = "0x1A07D8C", Length = "0x68")]
	[FreeFunction("ShaderScripting::SetGlobalConstantBuffer")]
	[Token(Token = "0x6000464")]
	private static void SetGlobalConstantBufferImpl(int name, ComputeBuffer value, int offset, int size) { }

	[Address(RVA = "0x1A07DF4", Offset = "0x1A07DF4", Length = "0x5C")]
	[Token(Token = "0x600046F")]
	private static void SetGlobalConstantBufferImpl_Injected(int name, IntPtr value, int offset, int size) { }

	[Address(RVA = "0x1A07E50", Offset = "0x1A07E50", Length = "0x4C")]
	[Token(Token = "0x6000465")]
	public static void SetGlobalFloat(int nameID, float value) { }

	[Address(RVA = "0x1A07D40", Offset = "0x1A07D40", Length = "0x4C")]
	[FreeFunction("ShaderScripting::SetGlobalFloat")]
	[Token(Token = "0x6000463")]
	private static void SetGlobalFloatImpl(int name, float value) { }

	[Address(RVA = "0x1A07B58", Offset = "0x1A07B58", Length = "0x170")]
	[FreeFunction("ShaderScripting::TagToID")]
	[Token(Token = "0x6000461")]
	internal static int TagToID(string name) { }

	[Address(RVA = "0x1A07CC8", Offset = "0x1A07CC8", Length = "0x3C")]
	[Token(Token = "0x600046D")]
	private static int TagToID_Injected(ref ManagedSpanWrapper name) { }

}

