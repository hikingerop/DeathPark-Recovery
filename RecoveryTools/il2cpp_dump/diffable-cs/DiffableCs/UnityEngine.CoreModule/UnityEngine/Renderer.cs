namespace UnityEngine;

[NativeHeader("Runtime/Graphics/Renderer.h")]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[RequireComponent(typeof(Transform))]
[Token(Token = "0x20000D0")]
[UsedByNativeCode]
public class Renderer : Component
{

	[Token(Token = "0x170000CA")]
	public bool enabled
	{
		[Address(RVA = "0x1A068AC", Offset = "0x1A068AC", Length = "0x78")]
		[Token(Token = "0x6000427")]
		 get { } //Length: 120
		[Address(RVA = "0x1A06960", Offset = "0x1A06960", Length = "0x80")]
		[Token(Token = "0x6000428")]
		 set { } //Length: 128
	}

	[Token(Token = "0x170000D0")]
	public bool isPartOfStaticBatch
	{
		[Address(RVA = "0x1A06DB8", Offset = "0x1A06DB8", Length = "0x78")]
		[NativeName("IsPartOfStaticBatch")]
		[Token(Token = "0x600042E")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000CB")]
	public LightProbeUsage lightProbeUsage
	{
		[Address(RVA = "0x1A06A24", Offset = "0x1A06A24", Length = "0x80")]
		[Token(Token = "0x6000429")]
		 set { } //Length: 128
	}

	[Token(Token = "0x170000C9")]
	public Bounds localBounds
	{
		[Address(RVA = "0x1A062A4", Offset = "0x1A062A4", Length = "0x80")]
		[NativeName("SetLocalAABB")]
		[Token(Token = "0x600041F")]
		 set { } //Length: 128
	}

	[Token(Token = "0x170000D2")]
	public Material material
	{
		[Address(RVA = "0x1A06FDC", Offset = "0x1A06FDC", Length = "0x4")]
		[Token(Token = "0x6000433")]
		 get { } //Length: 4
		[Address(RVA = "0x1A06FE0", Offset = "0x1A06FE0", Length = "0x4")]
		[Token(Token = "0x6000434")]
		 set { } //Length: 4
	}

	[Token(Token = "0x170000D1")]
	public Material[] materials
	{
		[Address(RVA = "0x1A06FD4", Offset = "0x1A06FD4", Length = "0x4")]
		[Token(Token = "0x6000431")]
		 get { } //Length: 4
		[Address(RVA = "0x1A06FD8", Offset = "0x1A06FD8", Length = "0x4")]
		[Token(Token = "0x6000432")]
		 set { } //Length: 4
	}

	[Token(Token = "0x170000D3")]
	public Material sharedMaterial
	{
		[Address(RVA = "0x1A06FE4", Offset = "0x1A06FE4", Length = "0x4")]
		[Token(Token = "0x6000435")]
		 get { } //Length: 4
		[Address(RVA = "0x1A06FE8", Offset = "0x1A06FE8", Length = "0x4")]
		[Token(Token = "0x6000436")]
		 set { } //Length: 4
	}

	[Token(Token = "0x170000D4")]
	public Material[] sharedMaterials
	{
		[Address(RVA = "0x1A06FEC", Offset = "0x1A06FEC", Length = "0x4")]
		[Token(Token = "0x6000437")]
		 get { } //Length: 4
		[Address(RVA = "0x1A06FF0", Offset = "0x1A06FF0", Length = "0x4")]
		[Token(Token = "0x6000438")]
		 set { } //Length: 4
	}

	[Token(Token = "0x170000CE")]
	internal int sortingGroupID
	{
		[Address(RVA = "0x1A06C50", Offset = "0x1A06C50", Length = "0x78")]
		[Token(Token = "0x600042C")]
		internal get { } //Length: 120
	}

	[Token(Token = "0x170000CF")]
	internal int sortingGroupOrder
	{
		[Address(RVA = "0x1A06D04", Offset = "0x1A06D04", Length = "0x78")]
		[Token(Token = "0x600042D")]
		internal get { } //Length: 120
	}

	[Token(Token = "0x170000CC")]
	public int sortingLayerID
	{
		[Address(RVA = "0x1A06AE8", Offset = "0x1A06AE8", Length = "0x78")]
		[Token(Token = "0x600042A")]
		 get { } //Length: 120
	}

	[Token(Token = "0x170000CD")]
	public int sortingOrder
	{
		[Address(RVA = "0x1A06B9C", Offset = "0x1A06B9C", Length = "0x78")]
		[Token(Token = "0x600042B")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x19F12B8", Offset = "0x19F12B8", Length = "0x8")]
	[Token(Token = "0x600043A")]
	public Renderer() { }

	[Address(RVA = "0x1A066B4", Offset = "0x1A066B4", Length = "0x80")]
	[FreeFunction(Name = "RendererScripting::GetSharedMaterialArray", HasExplicitThis = True)]
	[Token(Token = "0x6000424")]
	private void CopySharedMaterialArray(out Material[] m) { }

	[Address(RVA = "0x1A06734", Offset = "0x1A06734", Length = "0x44")]
	[Token(Token = "0x6000440")]
	private static void CopySharedMaterialArray_Injected(IntPtr _unity_self, out Material[] m) { }

	[Address(RVA = "0x1A068AC", Offset = "0x1A068AC", Length = "0x78")]
	[Token(Token = "0x6000427")]
	public bool get_enabled() { }

	[Address(RVA = "0x1A06924", Offset = "0x1A06924", Length = "0x3C")]
	[Token(Token = "0x6000442")]
	private static bool get_enabled_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A06DB8", Offset = "0x1A06DB8", Length = "0x78")]
	[NativeName("IsPartOfStaticBatch")]
	[Token(Token = "0x600042E")]
	public bool get_isPartOfStaticBatch() { }

	[Address(RVA = "0x1A06E30", Offset = "0x1A06E30", Length = "0x3C")]
	[Token(Token = "0x6000449")]
	private static bool get_isPartOfStaticBatch_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A06FDC", Offset = "0x1A06FDC", Length = "0x4")]
	[Token(Token = "0x6000433")]
	public Material get_material() { }

	[Address(RVA = "0x1A06FD4", Offset = "0x1A06FD4", Length = "0x4")]
	[Token(Token = "0x6000431")]
	public Material[] get_materials() { }

	[Address(RVA = "0x1A06FE4", Offset = "0x1A06FE4", Length = "0x4")]
	[Token(Token = "0x6000435")]
	public Material get_sharedMaterial() { }

	[Address(RVA = "0x1A06FEC", Offset = "0x1A06FEC", Length = "0x4")]
	[Token(Token = "0x6000437")]
	public Material[] get_sharedMaterials() { }

	[Address(RVA = "0x1A06C50", Offset = "0x1A06C50", Length = "0x78")]
	[Token(Token = "0x600042C")]
	internal int get_sortingGroupID() { }

	[Address(RVA = "0x1A06CC8", Offset = "0x1A06CC8", Length = "0x3C")]
	[Token(Token = "0x6000447")]
	private static int get_sortingGroupID_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A06D04", Offset = "0x1A06D04", Length = "0x78")]
	[Token(Token = "0x600042D")]
	internal int get_sortingGroupOrder() { }

	[Address(RVA = "0x1A06D7C", Offset = "0x1A06D7C", Length = "0x3C")]
	[Token(Token = "0x6000448")]
	private static int get_sortingGroupOrder_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A06AE8", Offset = "0x1A06AE8", Length = "0x78")]
	[Token(Token = "0x600042A")]
	public int get_sortingLayerID() { }

	[Address(RVA = "0x1A06B60", Offset = "0x1A06B60", Length = "0x3C")]
	[Token(Token = "0x6000445")]
	private static int get_sortingLayerID_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A06B9C", Offset = "0x1A06B9C", Length = "0x78")]
	[Token(Token = "0x600042B")]
	public int get_sortingOrder() { }

	[Address(RVA = "0x1A06C14", Offset = "0x1A06C14", Length = "0x3C")]
	[Token(Token = "0x6000446")]
	private static int get_sortingOrder_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A06368", Offset = "0x1A06368", Length = "0x94")]
	[FreeFunction(Name = "RendererScripting::GetMaterial", HasExplicitThis = True)]
	[Token(Token = "0x6000420")]
	private Material GetMaterial() { }

	[Address(RVA = "0x1A063FC", Offset = "0x1A063FC", Length = "0x3C")]
	[Token(Token = "0x600043C")]
	private static IntPtr GetMaterial_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A06600", Offset = "0x1A06600", Length = "0x78")]
	[FreeFunction(Name = "RendererScripting::GetMaterialArray", HasExplicitThis = True)]
	[Token(Token = "0x6000423")]
	private Material[] GetMaterialArray() { }

	[Address(RVA = "0x1A06678", Offset = "0x1A06678", Length = "0x3C")]
	[Token(Token = "0x600043F")]
	private static Material[] GetMaterialArray_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A06E6C", Offset = "0x1A06E6C", Length = "0x78")]
	[Token(Token = "0x600042F")]
	private int GetMaterialCount() { }

	[Address(RVA = "0x1A06EE4", Offset = "0x1A06EE4", Length = "0x3C")]
	[Token(Token = "0x600044A")]
	private static int GetMaterialCount_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A06438", Offset = "0x1A06438", Length = "0x94")]
	[FreeFunction(Name = "RendererScripting::GetSharedMaterial", HasExplicitThis = True)]
	[Token(Token = "0x6000421")]
	private Material GetSharedMaterial() { }

	[Address(RVA = "0x1A064CC", Offset = "0x1A064CC", Length = "0x3C")]
	[Token(Token = "0x600043D")]
	private static IntPtr GetSharedMaterial_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A06F20", Offset = "0x1A06F20", Length = "0x78")]
	[NativeName("GetMaterialArray")]
	[Token(Token = "0x6000430")]
	private Material[] GetSharedMaterialArray() { }

	[Address(RVA = "0x1A06F98", Offset = "0x1A06F98", Length = "0x3C")]
	[Token(Token = "0x600044B")]
	private static Material[] GetSharedMaterialArray_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A06FF4", Offset = "0x1A06FF4", Length = "0x10C")]
	[Token(Token = "0x6000439")]
	public void GetSharedMaterials(List<Material> m) { }

	[Address(RVA = "0x1A06960", Offset = "0x1A06960", Length = "0x80")]
	[Token(Token = "0x6000428")]
	public void set_enabled(bool value) { }

	[Address(RVA = "0x1A069E0", Offset = "0x1A069E0", Length = "0x44")]
	[Token(Token = "0x6000443")]
	private static void set_enabled_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1A06A24", Offset = "0x1A06A24", Length = "0x80")]
	[Token(Token = "0x6000429")]
	public void set_lightProbeUsage(LightProbeUsage value) { }

	[Address(RVA = "0x1A06AA4", Offset = "0x1A06AA4", Length = "0x44")]
	[Token(Token = "0x6000444")]
	private static void set_lightProbeUsage_Injected(IntPtr _unity_self, LightProbeUsage value) { }

	[Address(RVA = "0x1A062A4", Offset = "0x1A062A4", Length = "0x80")]
	[NativeName("SetLocalAABB")]
	[Token(Token = "0x600041F")]
	public void set_localBounds(Bounds value) { }

	[Address(RVA = "0x1A06324", Offset = "0x1A06324", Length = "0x44")]
	[Token(Token = "0x600043B")]
	private static void set_localBounds_Injected(IntPtr _unity_self, in Bounds value) { }

	[Address(RVA = "0x1A06FE0", Offset = "0x1A06FE0", Length = "0x4")]
	[Token(Token = "0x6000434")]
	public void set_material(Material value) { }

	[Address(RVA = "0x1A06FD8", Offset = "0x1A06FD8", Length = "0x4")]
	[Token(Token = "0x6000432")]
	public void set_materials(Material[] value) { }

	[Address(RVA = "0x1A06FE8", Offset = "0x1A06FE8", Length = "0x4")]
	[Token(Token = "0x6000436")]
	public void set_sharedMaterial(Material value) { }

	[Address(RVA = "0x1A06FF0", Offset = "0x1A06FF0", Length = "0x4")]
	[Token(Token = "0x6000438")]
	public void set_sharedMaterials(Material[] value) { }

	[Address(RVA = "0x1A06508", Offset = "0x1A06508", Length = "0xB4")]
	[FreeFunction(Name = "RendererScripting::SetMaterial", HasExplicitThis = True)]
	[Token(Token = "0x6000422")]
	private void SetMaterial(Material m) { }

	[Address(RVA = "0x1A065BC", Offset = "0x1A065BC", Length = "0x44")]
	[Token(Token = "0x600043E")]
	private static void SetMaterial_Injected(IntPtr _unity_self, IntPtr m) { }

	[Address(RVA = "0x1A0688C", Offset = "0x1A0688C", Length = "0x20")]
	[Token(Token = "0x6000426")]
	private void SetMaterialArray(Material[] m) { }

	[Address(RVA = "0x1A06778", Offset = "0x1A06778", Length = "0xC0")]
	[FreeFunction(Name = "RendererScripting::SetMaterialArray", HasExplicitThis = True)]
	[Token(Token = "0x6000425")]
	private void SetMaterialArray(Material[] m, int length) { }

	[Address(RVA = "0x1A06838", Offset = "0x1A06838", Length = "0x54")]
	[Token(Token = "0x6000441")]
	private static void SetMaterialArray_Injected(IntPtr _unity_self, Material[] m, int length) { }

}

