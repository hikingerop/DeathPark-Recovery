namespace UnityEngine;

[NativeClass("UI::CanvasRenderer")]
[NativeHeader("Modules/UI/CanvasRenderer.h")]
[Token(Token = "0x2000004")]
public sealed class CanvasRenderer : Component
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000001")]
	private bool <isMask>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000008")]
	public int absoluteDepth
	{
		[Address(RVA = "0x1CD5A50", Offset = "0x1CD5A50", Length = "0x78")]
		[Token(Token = "0x6000014")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700000B")]
	public Vector2 clippingSoftness
	{
		[Address(RVA = "0x1CD5FB0", Offset = "0x1CD5FB0", Length = "0x84")]
		[Token(Token = "0x600001B")]
		 set { } //Length: 132
	}

	[NativeProperty("ShouldCull", False, TargetType::Function (0))]
	[Token(Token = "0x1700000A")]
	public bool cull
	{
		[Address(RVA = "0x1CD5BB8", Offset = "0x1CD5BB8", Length = "0x78")]
		[Token(Token = "0x6000016")]
		 get { } //Length: 120
		[Address(RVA = "0x1CD5C6C", Offset = "0x1CD5C6C", Length = "0x80")]
		[Token(Token = "0x6000017")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000009")]
	public bool hasMoved
	{
		[Address(RVA = "0x1CD5B04", Offset = "0x1CD5B04", Length = "0x78")]
		[Token(Token = "0x6000015")]
		 get { } //Length: 120
	}

	[Token(Token = "0x17000005")]
	public bool hasPopInstruction
	{
		[Address(RVA = "0x1CD5750", Offset = "0x1CD5750", Length = "0x80")]
		[Token(Token = "0x6000010")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000006")]
	public int materialCount
	{
		[Address(RVA = "0x1CD5814", Offset = "0x1CD5814", Length = "0x78")]
		[Token(Token = "0x6000011")]
		 get { } //Length: 120
		[Address(RVA = "0x1CD58C8", Offset = "0x1CD58C8", Length = "0x80")]
		[Token(Token = "0x6000012")]
		 set { } //Length: 128
	}

	[Token(Token = "0x17000007")]
	public int popMaterialCount
	{
		[Address(RVA = "0x1CD598C", Offset = "0x1CD598C", Length = "0x80")]
		[Token(Token = "0x6000013")]
		 set { } //Length: 128
	}

	[Address(RVA = "0x1CD6B24", Offset = "0x1CD6B24", Length = "0x8")]
	[Token(Token = "0x600002B")]
	public CanvasRenderer() { }

	[Address(RVA = "0x1CD6A88", Offset = "0x1CD6A88", Length = "0x9C")]
	[Token(Token = "0x6000027")]
	public static void AddUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector4> uv2S, List<Vector4> uv3S, List<Vector3> normals, List<Vector4> tangents) { }

	[Address(RVA = "0x1CD6634", Offset = "0x1CD6634", Length = "0x78")]
	[Token(Token = "0x6000022")]
	public void Clear() { }

	[Address(RVA = "0x1CD66AC", Offset = "0x1CD66AC", Length = "0x3C")]
	[Token(Token = "0x600003E")]
	private static void Clear_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD6950", Offset = "0x1CD6950", Length = "0x9C")]
	[Token(Token = "0x6000026")]
	public static void CreateUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector4> uv2S, List<Vector4> uv3S, List<Vector3> normals, List<Vector4> tangents, List<Int32> indices) { }

	[Address(RVA = "0x1CD69EC", Offset = "0x1CD69EC", Length = "0x9C")]
	[StaticAccessor("UI", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x600002A")]
	private static void CreateUIVertexStreamInternal(object verts, object positions, object colors, object uv0S, object uv1S, object uv2S, object uv3S, object normals, object tangents, object indices) { }

	[Address(RVA = "0x1CD6078", Offset = "0x1CD6078", Length = "0x78")]
	[Token(Token = "0x600001C")]
	public void DisableRectClipping() { }

	[Address(RVA = "0x1CD60F0", Offset = "0x1CD60F0", Length = "0x3C")]
	[Token(Token = "0x6000038")]
	private static void DisableRectClipping_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD5EDC", Offset = "0x1CD5EDC", Length = "0x90")]
	[Token(Token = "0x600001A")]
	public void EnableRectClipping(Rect rect) { }

	[Address(RVA = "0x1CD5F6C", Offset = "0x1CD5F6C", Length = "0x44")]
	[Token(Token = "0x6000036")]
	private static void EnableRectClipping_Injected(IntPtr _unity_self, in Rect rect) { }

	[Address(RVA = "0x1CD5A50", Offset = "0x1CD5A50", Length = "0x78")]
	[Token(Token = "0x6000014")]
	public int get_absoluteDepth() { }

	[Address(RVA = "0x1CD5AC8", Offset = "0x1CD5AC8", Length = "0x3C")]
	[Token(Token = "0x6000030")]
	private static int get_absoluteDepth_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD5BB8", Offset = "0x1CD5BB8", Length = "0x78")]
	[Token(Token = "0x6000016")]
	public bool get_cull() { }

	[Address(RVA = "0x1CD5C30", Offset = "0x1CD5C30", Length = "0x3C")]
	[Token(Token = "0x6000032")]
	private static bool get_cull_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD5B04", Offset = "0x1CD5B04", Length = "0x78")]
	[Token(Token = "0x6000015")]
	public bool get_hasMoved() { }

	[Address(RVA = "0x1CD5B7C", Offset = "0x1CD5B7C", Length = "0x3C")]
	[Token(Token = "0x6000031")]
	private static bool get_hasMoved_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD5814", Offset = "0x1CD5814", Length = "0x78")]
	[Token(Token = "0x6000011")]
	public int get_materialCount() { }

	[Address(RVA = "0x1CD588C", Offset = "0x1CD588C", Length = "0x3C")]
	[Token(Token = "0x600002D")]
	private static int get_materialCount_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1CD66E8", Offset = "0x1CD66E8", Length = "0x14")]
	[Token(Token = "0x6000023")]
	public float GetAlpha() { }

	[Address(RVA = "0x1CD5E04", Offset = "0x1CD5E04", Length = "0x94")]
	[Token(Token = "0x6000019")]
	public Color GetColor() { }

	[Address(RVA = "0x1CD5E98", Offset = "0x1CD5E98", Length = "0x44")]
	[Token(Token = "0x6000035")]
	private static void GetColor_Injected(IntPtr _unity_self, out Color ret) { }

	[Address(RVA = "0x1CD5FB0", Offset = "0x1CD5FB0", Length = "0x84")]
	[Token(Token = "0x600001B")]
	public void set_clippingSoftness(Vector2 value) { }

	[Address(RVA = "0x1CD6034", Offset = "0x1CD6034", Length = "0x44")]
	[Token(Token = "0x6000037")]
	private static void set_clippingSoftness_Injected(IntPtr _unity_self, in Vector2 value) { }

	[Address(RVA = "0x1CD5C6C", Offset = "0x1CD5C6C", Length = "0x80")]
	[Token(Token = "0x6000017")]
	public void set_cull(bool value) { }

	[Address(RVA = "0x1CD5CEC", Offset = "0x1CD5CEC", Length = "0x44")]
	[Token(Token = "0x6000033")]
	private static void set_cull_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1CD5750", Offset = "0x1CD5750", Length = "0x80")]
	[Token(Token = "0x6000010")]
	public void set_hasPopInstruction(bool value) { }

	[Address(RVA = "0x1CD57D0", Offset = "0x1CD57D0", Length = "0x44")]
	[Token(Token = "0x600002C")]
	private static void set_hasPopInstruction_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1CD58C8", Offset = "0x1CD58C8", Length = "0x80")]
	[Token(Token = "0x6000012")]
	public void set_materialCount(int value) { }

	[Address(RVA = "0x1CD5948", Offset = "0x1CD5948", Length = "0x44")]
	[Token(Token = "0x600002E")]
	private static void set_materialCount_Injected(IntPtr _unity_self, int value) { }

	[Address(RVA = "0x1CD598C", Offset = "0x1CD598C", Length = "0x80")]
	[Token(Token = "0x6000013")]
	public void set_popMaterialCount(int value) { }

	[Address(RVA = "0x1CD5A0C", Offset = "0x1CD5A0C", Length = "0x44")]
	[Token(Token = "0x600002F")]
	private static void set_popMaterialCount_Injected(IntPtr _unity_self, int value) { }

	[Address(RVA = "0x1CD6444", Offset = "0x1CD6444", Length = "0xB4")]
	[Token(Token = "0x6000020")]
	public void SetAlphaTexture(Texture texture) { }

	[Address(RVA = "0x1CD64F8", Offset = "0x1CD64F8", Length = "0x44")]
	[Token(Token = "0x600003C")]
	private static void SetAlphaTexture_Injected(IntPtr _unity_self, IntPtr texture) { }

	[Address(RVA = "0x1CD5D30", Offset = "0x1CD5D30", Length = "0x90")]
	[Token(Token = "0x6000018")]
	public void SetColor(Color color) { }

	[Address(RVA = "0x1CD5DC0", Offset = "0x1CD5DC0", Length = "0x44")]
	[Token(Token = "0x6000034")]
	private static void SetColor_Injected(IntPtr _unity_self, in Color color) { }

	[Address(RVA = "0x1CD66FC", Offset = "0x1CD66FC", Length = "0xA4")]
	[Token(Token = "0x6000024")]
	public void SetMaterial(Material material, Texture texture) { }

	[Address(RVA = "0x1CD612C", Offset = "0x1CD612C", Length = "0xBC")]
	[Token(Token = "0x600001D")]
	public void SetMaterial(Material material, int index) { }

	[Address(RVA = "0x1CD61E8", Offset = "0x1CD61E8", Length = "0x54")]
	[Token(Token = "0x6000039")]
	private static void SetMaterial_Injected(IntPtr _unity_self, IntPtr material, int index) { }

	[Address(RVA = "0x1CD653C", Offset = "0x1CD653C", Length = "0xB4")]
	[Token(Token = "0x6000021")]
	public void SetMesh(Mesh mesh) { }

	[Address(RVA = "0x1CD65F0", Offset = "0x1CD65F0", Length = "0x44")]
	[Token(Token = "0x600003D")]
	private static void SetMesh_Injected(IntPtr _unity_self, IntPtr mesh) { }

	[Address(RVA = "0x1CD623C", Offset = "0x1CD623C", Length = "0xBC")]
	[Token(Token = "0x600001E")]
	public void SetPopMaterial(Material material, int index) { }

	[Address(RVA = "0x1CD62F8", Offset = "0x1CD62F8", Length = "0x54")]
	[Token(Token = "0x600003A")]
	private static void SetPopMaterial_Injected(IntPtr _unity_self, IntPtr material, int index) { }

	[Address(RVA = "0x1CD634C", Offset = "0x1CD634C", Length = "0xB4")]
	[Token(Token = "0x600001F")]
	public void SetTexture(Texture texture) { }

	[Address(RVA = "0x1CD6400", Offset = "0x1CD6400", Length = "0x44")]
	[Token(Token = "0x600003B")]
	private static void SetTexture_Injected(IntPtr _unity_self, IntPtr texture) { }

	[Address(RVA = "0x1CD690C", Offset = "0x1CD690C", Length = "0x44")]
	[StaticAccessor("UI", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000028")]
	private static void SplitIndicesStreamsInternal(object verts, object indices) { }

	[Address(RVA = "0x1CD67A0", Offset = "0x1CD67A0", Length = "0xD0")]
	[Token(Token = "0x6000025")]
	public static void SplitUIVertexStreams(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector4> uv0S, List<Vector4> uv1S, List<Vector4> uv2S, List<Vector4> uv3S, List<Vector3> normals, List<Vector4> tangents, List<Int32> indices) { }

	[Address(RVA = "0x1CD6870", Offset = "0x1CD6870", Length = "0x9C")]
	[StaticAccessor("UI", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000029")]
	private static void SplitUIVertexStreamsInternal(object verts, object positions, object colors, object uv0S, object uv1S, object uv2S, object uv3S, object normals, object tangents) { }

}

