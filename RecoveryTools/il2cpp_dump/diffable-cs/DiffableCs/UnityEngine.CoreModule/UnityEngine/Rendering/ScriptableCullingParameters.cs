namespace UnityEngine.Rendering;

[Token(Token = "0x2000312")]
[UsedByNativeCode]
public struct ScriptableCullingParameters : IEquatable<ScriptableCullingParameters>
{
	[CompilerGenerated]
	[Token(Token = "0x2000313")]
	[UnsafeValueType]
	internal struct <m_CullingPlanes>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400093E")]
		public byte FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[Token(Token = "0x2000314")]
	[UnsafeValueType]
	internal struct <m_LayerFarCullDistances>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400093F")]
		public float FixedElementField; //Field offset: 0x0

	}

	[Token(Token = "0x4000926")]
	public static readonly int maximumCullingPlaneCount; //Field offset: 0x0
	[Token(Token = "0x400092C")]
	public static readonly int layerCount; //Field offset: 0x4
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000925")]
	private LODParameters m_LODParameters; //Field offset: 0x0
	[FieldOffset(Offset = "0x1C")]
	[FixedBuffer(typeof(byte), 160)]
	[Token(Token = "0x4000927")]
	internal <m_CullingPlanes>e__FixedBuffer m_CullingPlanes; //Field offset: 0x1C
	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x4000928")]
	private int m_CullingPlaneCount; //Field offset: 0xBC
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000929")]
	private uint m_CullingMask; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x400092A")]
	private ulong m_SceneMask; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x400092B")]
	private ulong m_ViewID; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[FixedBuffer(typeof(float), 32)]
	[Token(Token = "0x400092D")]
	internal <m_LayerFarCullDistances>e__FixedBuffer m_LayerFarCullDistances; //Field offset: 0xD8
	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x400092E")]
	private int m_LayerCull; //Field offset: 0x158
	[FieldOffset(Offset = "0x15C")]
	[Token(Token = "0x400092F")]
	private Matrix4x4 m_CullingMatrix; //Field offset: 0x15C
	[FieldOffset(Offset = "0x19C")]
	[Token(Token = "0x4000930")]
	private Vector3 m_Origin; //Field offset: 0x19C
	[FieldOffset(Offset = "0x1A8")]
	[Token(Token = "0x4000931")]
	private float m_ShadowDistance; //Field offset: 0x1A8
	[FieldOffset(Offset = "0x1AC")]
	[Token(Token = "0x4000932")]
	private float m_ShadowNearPlaneOffset; //Field offset: 0x1AC
	[FieldOffset(Offset = "0x1B0")]
	[Token(Token = "0x4000933")]
	private CullingOptions m_CullingOptions; //Field offset: 0x1B0
	[FieldOffset(Offset = "0x1B4")]
	[Token(Token = "0x4000934")]
	private ReflectionProbeSortingCriteria m_ReflectionProbeSortingCriteria; //Field offset: 0x1B4
	[FieldOffset(Offset = "0x1B8")]
	[Token(Token = "0x4000935")]
	private CameraProperties m_CameraProperties; //Field offset: 0x1B8
	[FieldOffset(Offset = "0x59C")]
	[Token(Token = "0x4000936")]
	private float m_AccurateOcclusionThreshold; //Field offset: 0x59C
	[FieldOffset(Offset = "0x5A0")]
	[Token(Token = "0x4000937")]
	private int m_MaximumPortalCullingJobs; //Field offset: 0x5A0
	[FieldOffset(Offset = "0x5A4")]
	[Token(Token = "0x4000938")]
	private Matrix4x4 m_StereoViewMatrix; //Field offset: 0x5A4
	[FieldOffset(Offset = "0x5E4")]
	[Token(Token = "0x4000939")]
	private Matrix4x4 m_StereoProjectionMatrix; //Field offset: 0x5E4
	[FieldOffset(Offset = "0x624")]
	[Token(Token = "0x400093A")]
	private float m_StereoSeparationDistance; //Field offset: 0x624
	[FieldOffset(Offset = "0x628")]
	[Token(Token = "0x400093B")]
	private int m_maximumVisibleLights; //Field offset: 0x628
	[FieldOffset(Offset = "0x62C")]
	[Token(Token = "0x400093C")]
	private bool m_ConservativeEnclosingSphere; //Field offset: 0x62C
	[FieldOffset(Offset = "0x630")]
	[Token(Token = "0x400093D")]
	private int m_NumIterationsEnclosingSphere; //Field offset: 0x630

	[Token(Token = "0x1700029A")]
	public CullingOptions cullingOptions
	{
		[Address(RVA = "0x1A62B44", Offset = "0x1A62B44", Length = "0x8")]
		[Token(Token = "0x600116D")]
		 get { } //Length: 8
		[Address(RVA = "0x1A62B4C", Offset = "0x1A62B4C", Length = "0x8")]
		[Token(Token = "0x600116E")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000299")]
	public int cullingPlaneCount
	{
		[Address(RVA = "0x1A62B3C", Offset = "0x1A62B3C", Length = "0x8")]
		[Token(Token = "0x600116C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A63584", Offset = "0x1A63584", Length = "0x50")]
	[Token(Token = "0x6001174")]
	private static ScriptableCullingParameters() { }

	[Address(RVA = "0x1A62D44", Offset = "0x1A62D44", Length = "0x3D0")]
	[Token(Token = "0x6001171")]
	public override bool Equals(ScriptableCullingParameters other) { }

	[Address(RVA = "0x1A631B8", Offset = "0x1A631B8", Length = "0xFC")]
	[Token(Token = "0x6001172")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A62B44", Offset = "0x1A62B44", Length = "0x8")]
	[Token(Token = "0x600116D")]
	public CullingOptions get_cullingOptions() { }

	[Address(RVA = "0x1A62B3C", Offset = "0x1A62B3C", Length = "0x8")]
	[Token(Token = "0x600116C")]
	public int get_cullingPlaneCount() { }

	[Address(RVA = "0x1A62C18", Offset = "0x1A62C18", Length = "0x12C")]
	[Token(Token = "0x6001170")]
	public Plane GetCullingPlane(int index) { }

	[Address(RVA = "0x1A632B4", Offset = "0x1A632B4", Length = "0x23C")]
	[Token(Token = "0x6001173")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A62B54", Offset = "0x1A62B54", Length = "0xC4")]
	[Token(Token = "0x600116F")]
	public float GetLayerCullingDistance(int layerIndex) { }

	[Address(RVA = "0x1A62B4C", Offset = "0x1A62B4C", Length = "0x8")]
	[Token(Token = "0x600116E")]
	public void set_cullingOptions(CullingOptions value) { }

}

