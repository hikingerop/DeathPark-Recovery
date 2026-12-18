namespace UnityEngine;

[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/Material.h")]
[Token(Token = "0x20000D3")]
public class Material : object
{
	[Token(Token = "0x400025A")]
	private static readonly int k_ColorId; //Field offset: 0x0
	[Token(Token = "0x400025B")]
	private static readonly int k_MainTexId; //Field offset: 0x4

	[Token(Token = "0x170000E0")]
	public Color color
	{
		[Address(RVA = "0x1A08660", Offset = "0x1A08660", Length = "0x74")]
		[Token(Token = "0x6000479")]
		 get { } //Length: 116
		[Address(RVA = "0x1A08784", Offset = "0x1A08784", Length = "0xA4")]
		[Token(Token = "0x600047A")]
		 set { } //Length: 164
	}

	[NativeProperty("EnableInstancingVariants")]
	[Token(Token = "0x170000E3")]
	public bool enableInstancing
	{
		[Address(RVA = "0x1A0327C", Offset = "0x1A0327C", Length = "0x9C")]
		[Token(Token = "0x600048A")]
		 get { } //Length: 156
		[Address(RVA = "0x1A094EC", Offset = "0x1A094EC", Length = "0xAC")]
		[Token(Token = "0x600048B")]
		 set { } //Length: 172
	}

	[Token(Token = "0x170000E1")]
	public Texture mainTexture
	{
		[Address(RVA = "0x1A0882C", Offset = "0x1A0882C", Length = "0x74")]
		[Token(Token = "0x600047B")]
		 get { } //Length: 116
		[Address(RVA = "0x1A088A4", Offset = "0x1A088A4", Length = "0x7C")]
		[Token(Token = "0x600047C")]
		 set { } //Length: 124
	}

	[Token(Token = "0x170000E4")]
	public int passCount
	{
		[Address(RVA = "0x1A095DC", Offset = "0x1A095DC", Length = "0x9C")]
		[NativeName("GetShader()->GetPassCount")]
		[Token(Token = "0x600048C")]
		 get { } //Length: 156
	}

	[Token(Token = "0x170000E2")]
	public int renderQueue
	{
		[Address(RVA = "0x1A08B6C", Offset = "0x1A08B6C", Length = "0xAC")]
		[NativeName("SetCustomRenderQueue")]
		[Token(Token = "0x6000482")]
		 set { } //Length: 172
	}

	[Token(Token = "0x170000DF")]
	public Shader shader
	{
		[Address(RVA = "0x1A08450", Offset = "0x1A08450", Length = "0xB8")]
		[Token(Token = "0x6000477")]
		 get { } //Length: 184
		[Address(RVA = "0x1A08544", Offset = "0x1A08544", Length = "0xD8")]
		[Token(Token = "0x6000478")]
		 set { } //Length: 216
	}

	[Token(Token = "0x170000E5")]
	public String[] shaderKeywords
	{
		[Address(RVA = "0x1A09C98", Offset = "0x1A09C98", Length = "0x4")]
		[Token(Token = "0x6000492")]
		 get { } //Length: 4
		[Address(RVA = "0x1A09C9C", Offset = "0x1A09C9C", Length = "0x4")]
		[Token(Token = "0x6000493")]
		 set { } //Length: 4
	}

	[Address(RVA = "0x1A0AE04", Offset = "0x1A0AE04", Length = "0x1004")]
	[Token(Token = "0x60004B3")]
	private static Material() { }

	[Address(RVA = "0x1A081D8", Offset = "0x1A081D8", Length = "0x94")]
	[Token(Token = "0x6000473")]
	public Material(Shader shader) { }

	[Address(RVA = "0x1A0826C", Offset = "0x1A0826C", Length = "0x94")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000474")]
	public Material(Material source) { }

	[Address(RVA = "0x1A08300", Offset = "0x1A08300", Length = "0xA4")]
	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Creating materials from shader source string is no longer supported. Use Shader assets instead.", False)]
	[Token(Token = "0x6000475")]
	public Material(string contents) { }

	[Address(RVA = "0x1A09CA0", Offset = "0x1A09CA0", Length = "0x9C")]
	[Token(Token = "0x6000494")]
	public int ComputeCRC() { }

	[Address(RVA = "0x1A09D3C", Offset = "0x1A09D3C", Length = "0x3C")]
	[Token(Token = "0x60004CA")]
	private static int ComputeCRC_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A099B4", Offset = "0x1A099B4", Length = "0xD8")]
	[FreeFunction("MaterialScripting::CopyPropertiesFrom", HasExplicitThis = True)]
	[Token(Token = "0x600048F")]
	public void CopyPropertiesFromMaterial(Material mat) { }

	[Address(RVA = "0x1A09A8C", Offset = "0x1A09A8C", Length = "0x44")]
	[Token(Token = "0x60004C7")]
	private static void CopyPropertiesFromMaterial_Injected(IntPtr _unity_self, IntPtr mat) { }

	[Address(RVA = "0x1A0807C", Offset = "0x1A0807C", Length = "0xDC")]
	[FreeFunction("MaterialScripting::CreateWithMaterial")]
	[Token(Token = "0x6000471")]
	private static void CreateWithMaterial(Material self, Material source) { }

	[Address(RVA = "0x1A08158", Offset = "0x1A08158", Length = "0x44")]
	[Token(Token = "0x60004B5")]
	private static void CreateWithMaterial_Injected(Material self, IntPtr source) { }

	[Address(RVA = "0x1A07F5C", Offset = "0x1A07F5C", Length = "0xDC")]
	[FreeFunction("MaterialScripting::CreateWithShader")]
	[Token(Token = "0x6000470")]
	private static void CreateWithShader(Material self, Shader shader) { }

	[Address(RVA = "0x1A08038", Offset = "0x1A08038", Length = "0x44")]
	[Token(Token = "0x60004B4")]
	private static void CreateWithShader_Injected(Material self, IntPtr shader) { }

	[Address(RVA = "0x1A0819C", Offset = "0x1A0819C", Length = "0x3C")]
	[FreeFunction("MaterialScripting::CreateWithString")]
	[Token(Token = "0x6000472")]
	private static void CreateWithString(Material self) { }

	[Address(RVA = "0x1A08E60", Offset = "0x1A08E60", Length = "0x1C0")]
	[Token(Token = "0x6000484")]
	public void DisableKeyword(string keyword) { }

	[Address(RVA = "0x1A09484", Offset = "0x1A09484", Length = "0x2C")]
	[Token(Token = "0x6000489")]
	public void DisableKeyword(in LocalKeyword keyword) { }

	[Address(RVA = "0x1A09020", Offset = "0x1A09020", Length = "0x44")]
	[Token(Token = "0x60004BE")]
	private static void DisableKeyword_Injected(IntPtr _unity_self, ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A09368", Offset = "0x1A09368", Length = "0xAC")]
	[FreeFunction("MaterialScripting::DisableKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000487")]
	private void DisableLocalKeyword(LocalKeyword keyword) { }

	[Address(RVA = "0x1A09414", Offset = "0x1A09414", Length = "0x44")]
	[Token(Token = "0x60004C1")]
	private static void DisableLocalKeyword_Injected(IntPtr _unity_self, in LocalKeyword keyword) { }

	[Address(RVA = "0x1A09458", Offset = "0x1A09458", Length = "0x2C")]
	[Token(Token = "0x6000488")]
	public void EnableKeyword(in LocalKeyword keyword) { }

	[Address(RVA = "0x1A08C5C", Offset = "0x1A08C5C", Length = "0x1C0")]
	[Token(Token = "0x6000483")]
	public void EnableKeyword(string keyword) { }

	[Address(RVA = "0x1A08E1C", Offset = "0x1A08E1C", Length = "0x44")]
	[Token(Token = "0x60004BD")]
	private static void EnableKeyword_Injected(IntPtr _unity_self, ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A09278", Offset = "0x1A09278", Length = "0xAC")]
	[FreeFunction("MaterialScripting::EnableKeyword", HasExplicitThis = True)]
	[Token(Token = "0x6000486")]
	private void EnableLocalKeyword(LocalKeyword keyword) { }

	[Address(RVA = "0x1A09324", Offset = "0x1A09324", Length = "0x44")]
	[Token(Token = "0x60004C0")]
	private static void EnableLocalKeyword_Injected(IntPtr _unity_self, in LocalKeyword keyword) { }

	[Address(RVA = "0x1A096B4", Offset = "0x1A096B4", Length = "0x1CC")]
	[Token(Token = "0x600048D")]
	public int FindPass(string passName) { }

	[Address(RVA = "0x1A09880", Offset = "0x1A09880", Length = "0x44")]
	[Token(Token = "0x60004C5")]
	private static int FindPass_Injected(IntPtr _unity_self, ref ManagedSpanWrapper passName) { }

	[Address(RVA = "0x1A08660", Offset = "0x1A08660", Length = "0x74")]
	[Token(Token = "0x6000479")]
	public Color get_color() { }

	[Address(RVA = "0x1A0327C", Offset = "0x1A0327C", Length = "0x9C")]
	[Token(Token = "0x600048A")]
	public bool get_enableInstancing() { }

	[Address(RVA = "0x1A094B0", Offset = "0x1A094B0", Length = "0x3C")]
	[Token(Token = "0x60004C2")]
	private static bool get_enableInstancing_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0882C", Offset = "0x1A0882C", Length = "0x74")]
	[Token(Token = "0x600047B")]
	public Texture get_mainTexture() { }

	[Address(RVA = "0x1A095DC", Offset = "0x1A095DC", Length = "0x9C")]
	[NativeName("GetShader()->GetPassCount")]
	[Token(Token = "0x600048C")]
	public int get_passCount() { }

	[Address(RVA = "0x1A09678", Offset = "0x1A09678", Length = "0x3C")]
	[Token(Token = "0x60004C4")]
	private static int get_passCount_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A08450", Offset = "0x1A08450", Length = "0xB8")]
	[Token(Token = "0x6000477")]
	public Shader get_shader() { }

	[Address(RVA = "0x1A08508", Offset = "0x1A08508", Length = "0x3C")]
	[Token(Token = "0x60004B7")]
	private static IntPtr get_shader_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A09C98", Offset = "0x1A09C98", Length = "0x4")]
	[Token(Token = "0x6000492")]
	public String[] get_shaderKeywords() { }

	[Address(RVA = "0x1A08780", Offset = "0x1A08780", Length = "0x4")]
	[Token(Token = "0x60004B0")]
	public Color GetColor(int nameID) { }

	[Address(RVA = "0x1A0A51C", Offset = "0x1A0A51C", Length = "0xC8")]
	[NativeName("GetColorFromScript")]
	[Token(Token = "0x600049C")]
	private Color GetColorImpl(int name) { }

	[Address(RVA = "0x1A0A5E4", Offset = "0x1A0A5E4", Length = "0x54")]
	[Token(Token = "0x60004D2")]
	private static void GetColorImpl_Injected(IntPtr _unity_self, int name, out Color ret) { }

	[Address(RVA = "0x1A083A4", Offset = "0x1A083A4", Length = "0x84")]
	[Token(Token = "0x6000476")]
	internal static Material GetDefaultMaterial() { }

	[Address(RVA = "0x1A08428", Offset = "0x1A08428", Length = "0x28")]
	[Token(Token = "0x60004B6")]
	private static IntPtr GetDefaultMaterial_Injected() { }

	[Address(RVA = "0x1A086D4", Offset = "0x1A086D4", Length = "0xAC")]
	[NativeName("GetFirstPropertyNameIdByAttributeFromScript")]
	[Token(Token = "0x600047D")]
	private int GetFirstPropertyNameIdByAttribute(ShaderPropertyFlags attributeFlag) { }

	[Address(RVA = "0x1A08924", Offset = "0x1A08924", Length = "0x44")]
	[Token(Token = "0x60004B9")]
	private static int GetFirstPropertyNameIdByAttribute_Injected(IntPtr _unity_self, ShaderPropertyFlags attributeFlag) { }

	[Address(RVA = "0x1A0ADE0", Offset = "0x1A0ADE0", Length = "0x4")]
	[Token(Token = "0x60004AF")]
	public float GetFloat(int nameID) { }

	[Address(RVA = "0x1A0A42C", Offset = "0x1A0A42C", Length = "0xAC")]
	[NativeName("GetFloatFromScript")]
	[Token(Token = "0x600049B")]
	private float GetFloatImpl(int name) { }

	[Address(RVA = "0x1A0A4D8", Offset = "0x1A0A4D8", Length = "0x44")]
	[Token(Token = "0x60004D1")]
	private static float GetFloatImpl_Injected(IntPtr _unity_self, int name) { }

	[Address(RVA = "0x1A09AD0", Offset = "0x1A09AD0", Length = "0x9C")]
	[FreeFunction("MaterialScripting::GetShaderKeywords", HasExplicitThis = True)]
	[Token(Token = "0x6000490")]
	private String[] GetShaderKeywords() { }

	[Address(RVA = "0x1A09B6C", Offset = "0x1A09B6C", Length = "0x3C")]
	[Token(Token = "0x60004C8")]
	private static String[] GetShaderKeywords_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A088A0", Offset = "0x1A088A0", Length = "0x4")]
	[Token(Token = "0x60004B2")]
	public Texture GetTexture(int nameID) { }

	[Address(RVA = "0x1A0ADE4", Offset = "0x1A0ADE4", Length = "0x20")]
	[Token(Token = "0x60004B1")]
	public Texture GetTexture(string name) { }

	[Address(RVA = "0x1A0A638", Offset = "0x1A0A638", Length = "0xC8")]
	[NativeName("GetTextureFromScript")]
	[Token(Token = "0x600049D")]
	private Texture GetTextureImpl(int name) { }

	[Address(RVA = "0x1A0A700", Offset = "0x1A0A700", Length = "0x44")]
	[Token(Token = "0x60004D3")]
	private static IntPtr GetTextureImpl_Injected(IntPtr _unity_self, int name) { }

	[Address(RVA = "0x1A08B68", Offset = "0x1A08B68", Length = "0x4")]
	[Token(Token = "0x6000481")]
	public bool HasFloat(int nameID) { }

	[Address(RVA = "0x1A08A78", Offset = "0x1A08A78", Length = "0xAC")]
	[NativeName("HasFloatFromScript")]
	[Token(Token = "0x6000480")]
	private bool HasFloatImpl(int name) { }

	[Address(RVA = "0x1A08B24", Offset = "0x1A08B24", Length = "0x44")]
	[Token(Token = "0x60004BB")]
	private static bool HasFloatImpl_Injected(IntPtr _unity_self, int name) { }

	[Address(RVA = "0x1A08968", Offset = "0x1A08968", Length = "0xAC")]
	[NativeName("HasPropertyFromScript")]
	[Token(Token = "0x600047E")]
	public bool HasProperty(int nameID) { }

	[Address(RVA = "0x1A08A58", Offset = "0x1A08A58", Length = "0x20")]
	[Token(Token = "0x600047F")]
	public bool HasProperty(string name) { }

	[Address(RVA = "0x1A08A14", Offset = "0x1A08A14", Length = "0x44")]
	[Token(Token = "0x60004BA")]
	private static bool HasProperty_Injected(IntPtr _unity_self, int nameID) { }

	[Address(RVA = "0x1A09064", Offset = "0x1A09064", Length = "0x1D0")]
	[Token(Token = "0x6000485")]
	public bool IsKeywordEnabled(string keyword) { }

	[Address(RVA = "0x1A09234", Offset = "0x1A09234", Length = "0x44")]
	[Token(Token = "0x60004BF")]
	private static bool IsKeywordEnabled_Injected(IntPtr _unity_self, ref ManagedSpanWrapper keyword) { }

	[Address(RVA = "0x1A08784", Offset = "0x1A08784", Length = "0xA4")]
	[Token(Token = "0x600047A")]
	public void set_color(Color value) { }

	[Address(RVA = "0x1A094EC", Offset = "0x1A094EC", Length = "0xAC")]
	[Token(Token = "0x600048B")]
	public void set_enableInstancing(bool value) { }

	[Address(RVA = "0x1A09598", Offset = "0x1A09598", Length = "0x44")]
	[Token(Token = "0x60004C3")]
	private static void set_enableInstancing_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1A088A4", Offset = "0x1A088A4", Length = "0x7C")]
	[Token(Token = "0x600047C")]
	public void set_mainTexture(Texture value) { }

	[Address(RVA = "0x1A08B6C", Offset = "0x1A08B6C", Length = "0xAC")]
	[NativeName("SetCustomRenderQueue")]
	[Token(Token = "0x6000482")]
	public void set_renderQueue(int value) { }

	[Address(RVA = "0x1A08C18", Offset = "0x1A08C18", Length = "0x44")]
	[Token(Token = "0x60004BC")]
	private static void set_renderQueue_Injected(IntPtr _unity_self, int value) { }

	[Address(RVA = "0x1A08544", Offset = "0x1A08544", Length = "0xD8")]
	[Token(Token = "0x6000478")]
	public void set_shader(Shader value) { }

	[Address(RVA = "0x1A0861C", Offset = "0x1A0861C", Length = "0x44")]
	[Token(Token = "0x60004B8")]
	private static void set_shader_Injected(IntPtr _unity_self, IntPtr value) { }

	[Address(RVA = "0x1A09C9C", Offset = "0x1A09C9C", Length = "0x4")]
	[Token(Token = "0x6000493")]
	public void set_shaderKeywords(String[] value) { }

	[Address(RVA = "0x1A0AD34", Offset = "0x1A0AD34", Length = "0x30")]
	[Token(Token = "0x60004AB")]
	public void SetBuffer(string name, GraphicsBuffer value) { }

	[Address(RVA = "0x1A08828", Offset = "0x1A08828", Length = "0x4")]
	[Token(Token = "0x60004A7")]
	public void SetColor(int nameID, Color value) { }

	[Address(RVA = "0x1A0AC64", Offset = "0x1A0AC64", Length = "0x50")]
	[Token(Token = "0x60004A6")]
	public void SetColor(string name, Color value) { }

	[Address(RVA = "0x1A09F90", Offset = "0x1A09F90", Length = "0xC4")]
	[NativeName("SetColorFromScript")]
	[Token(Token = "0x6000497")]
	private void SetColorImpl(int name, Color value) { }

	[Address(RVA = "0x1A0A054", Offset = "0x1A0A054", Length = "0x54")]
	[Token(Token = "0x60004CD")]
	private static void SetColorImpl_Injected(IntPtr _unity_self, int name, in Color value) { }

	[Address(RVA = "0x1A0AD64", Offset = "0x1A0AD64", Length = "0x4")]
	[Token(Token = "0x60004AC")]
	public void SetConstantBuffer(int nameID, ComputeBuffer value, int offset, int size) { }

	[Address(RVA = "0x1A0A2EC", Offset = "0x1A0A2EC", Length = "0xD4")]
	[NativeName("SetConstantBufferFromScript")]
	[Token(Token = "0x600049A")]
	private void SetConstantBufferImpl(int name, ComputeBuffer value, int offset, int size) { }

	[Address(RVA = "0x1A0A3C0", Offset = "0x1A0A3C0", Length = "0x6C")]
	[Token(Token = "0x60004D0")]
	private static void SetConstantBufferImpl_Injected(IntPtr _unity_self, int name, IntPtr value, int offset, int size) { }

	[Address(RVA = "0x1A0AC2C", Offset = "0x1A0AC2C", Length = "0x30")]
	[Token(Token = "0x60004A3")]
	public void SetFloat(string name, float value) { }

	[Address(RVA = "0x1A0AC5C", Offset = "0x1A0AC5C", Length = "0x4")]
	[Token(Token = "0x60004A4")]
	public void SetFloat(int nameID, float value) { }

	[Address(RVA = "0x1A0AA84", Offset = "0x1A0AA84", Length = "0xBC")]
	[Token(Token = "0x60004A0")]
	private void SetFloatArray(int name, Single[] values, int count) { }

	[Address(RVA = "0x1A0AD68", Offset = "0x1A0AD68", Length = "0x3C")]
	[Token(Token = "0x60004AD")]
	public void SetFloatArray(string name, Single[] values) { }

	[Address(RVA = "0x1A0A744", Offset = "0x1A0A744", Length = "0x144")]
	[FreeFunction(Name = "MaterialScripting::SetFloatArray", HasExplicitThis = True)]
	[Token(Token = "0x600049E")]
	private void SetFloatArrayImpl(int name, Single[] values, int count) { }

	[Address(RVA = "0x1A0A888", Offset = "0x1A0A888", Length = "0x5C")]
	[Token(Token = "0x60004D4")]
	private static void SetFloatArrayImpl_Injected(IntPtr _unity_self, int name, ref ManagedSpanWrapper values, int count) { }

	[Address(RVA = "0x1A09E80", Offset = "0x1A09E80", Length = "0xBC")]
	[NativeName("SetFloatFromScript")]
	[Token(Token = "0x6000496")]
	private void SetFloatImpl(int name, float value) { }

	[Address(RVA = "0x1A09F3C", Offset = "0x1A09F3C", Length = "0x54")]
	[Token(Token = "0x60004CC")]
	private static void SetFloatImpl_Injected(IntPtr _unity_self, int name, float value) { }

	[Address(RVA = "0x1A0A1DC", Offset = "0x1A0A1DC", Length = "0xBC")]
	[NativeName("SetBufferFromScript")]
	[Token(Token = "0x6000499")]
	private void SetGraphicsBufferImpl(int name, GraphicsBuffer value) { }

	[Address(RVA = "0x1A0A298", Offset = "0x1A0A298", Length = "0x54")]
	[Token(Token = "0x60004CF")]
	private static void SetGraphicsBufferImpl_Injected(IntPtr _unity_self, int name, IntPtr value) { }

	[Address(RVA = "0x1A0ABFC", Offset = "0x1A0ABFC", Length = "0x30")]
	[Token(Token = "0x60004A2")]
	public void SetInt(string name, int value) { }

	[Address(RVA = "0x1A0AC60", Offset = "0x1A0AC60", Length = "0x4")]
	[Token(Token = "0x60004A5")]
	public void SetInteger(int nameID, int value) { }

	[Address(RVA = "0x1A09D78", Offset = "0x1A09D78", Length = "0xB4")]
	[NativeName("SetIntFromScript")]
	[Token(Token = "0x6000495")]
	private void SetIntImpl(int name, int value) { }

	[Address(RVA = "0x1A09E2C", Offset = "0x1A09E2C", Length = "0x54")]
	[Token(Token = "0x60004CB")]
	private static void SetIntImpl_Injected(IntPtr _unity_self, int name, int value) { }

	[Address(RVA = "0x1A098C4", Offset = "0x1A098C4", Length = "0xAC")]
	[FreeFunction("MaterialScripting::SetPass", HasExplicitThis = True)]
	[Token(Token = "0x600048E")]
	public bool SetPass(int pass) { }

	[Address(RVA = "0x1A09970", Offset = "0x1A09970", Length = "0x44")]
	[Token(Token = "0x60004C6")]
	private static bool SetPass_Injected(IntPtr _unity_self, int pass) { }

	[Address(RVA = "0x1A09BA8", Offset = "0x1A09BA8", Length = "0xAC")]
	[FreeFunction("MaterialScripting::SetShaderKeywords", HasExplicitThis = True)]
	[Token(Token = "0x6000491")]
	private void SetShaderKeywords(String[] names) { }

	[Address(RVA = "0x1A09C54", Offset = "0x1A09C54", Length = "0x44")]
	[Token(Token = "0x60004C9")]
	private static void SetShaderKeywords_Injected(IntPtr _unity_self, String[] names) { }

	[Address(RVA = "0x1A08920", Offset = "0x1A08920", Length = "0x4")]
	[Token(Token = "0x60004AA")]
	public void SetTexture(int nameID, Texture value) { }

	[Address(RVA = "0x1A0AD04", Offset = "0x1A0AD04", Length = "0x30")]
	[Token(Token = "0x60004A9")]
	public void SetTexture(string name, Texture value) { }

	[Address(RVA = "0x1A0A0A8", Offset = "0x1A0A0A8", Length = "0xE0")]
	[NativeName("SetTextureFromScript")]
	[Token(Token = "0x6000498")]
	private void SetTextureImpl(int name, Texture value) { }

	[Address(RVA = "0x1A0A188", Offset = "0x1A0A188", Length = "0x54")]
	[Token(Token = "0x60004CE")]
	private static void SetTextureImpl_Injected(IntPtr _unity_self, int name, IntPtr value) { }

	[Address(RVA = "0x1A0ACB4", Offset = "0x1A0ACB4", Length = "0x50")]
	[Token(Token = "0x60004A8")]
	public void SetVector(string name, Vector4 value) { }

	[Address(RVA = "0x1A0AB40", Offset = "0x1A0AB40", Length = "0xBC")]
	[Token(Token = "0x60004A1")]
	private void SetVectorArray(int name, Vector4[] values, int count) { }

	[Address(RVA = "0x1A0ADA4", Offset = "0x1A0ADA4", Length = "0x3C")]
	[Token(Token = "0x60004AE")]
	public void SetVectorArray(string name, Vector4[] values) { }

	[Address(RVA = "0x1A0A8E4", Offset = "0x1A0A8E4", Length = "0x144")]
	[FreeFunction(Name = "MaterialScripting::SetVectorArray", HasExplicitThis = True)]
	[Token(Token = "0x600049F")]
	private void SetVectorArrayImpl(int name, Vector4[] values, int count) { }

	[Address(RVA = "0x1A0AA28", Offset = "0x1A0AA28", Length = "0x5C")]
	[Token(Token = "0x60004D5")]
	private static void SetVectorArrayImpl_Injected(IntPtr _unity_self, int name, ref ManagedSpanWrapper values, int count) { }

}

