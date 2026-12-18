namespace UnityEngine.Rendering;

[Token(Token = "0x200030D")]
[UsedByNativeCode]
public struct CameraProperties : IEquatable<CameraProperties>
{
	[CompilerGenerated]
	[Token(Token = "0x200030E")]
	[UnsafeValueType]
	internal struct <layerCullDistances>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000919")]
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[Token(Token = "0x200030F")]
	[UnsafeValueType]
	internal struct <m_CameraCullPlanes>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400091A")]
		public byte FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[Token(Token = "0x2000310")]
	[UnsafeValueType]
	internal struct <m_ShadowCullPlanes>e__FixedBuffer
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400091B")]
		public byte FixedElementField; //Field offset: 0x0

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008F8")]
	private Rect screenRect; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008F9")]
	private Vector3 viewDir; //Field offset: 0x10
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40008FA")]
	private float projectionNear; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008FB")]
	private float projectionFar; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40008FC")]
	private float cameraNear; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008FD")]
	private float cameraFar; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40008FE")]
	private float cameraAspect; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40008FF")]
	private Matrix4x4 cameraToWorld; //Field offset: 0x30
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000900")]
	private Matrix4x4 actualWorldToClip; //Field offset: 0x70
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000901")]
	private Matrix4x4 cameraClipToWorld; //Field offset: 0xB0
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000902")]
	private Matrix4x4 cameraWorldToClip; //Field offset: 0xF0
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x4000903")]
	private Matrix4x4 implicitProjection; //Field offset: 0x130
	[FieldOffset(Offset = "0x170")]
	[Token(Token = "0x4000904")]
	private Matrix4x4 stereoWorldToClipLeft; //Field offset: 0x170
	[FieldOffset(Offset = "0x1B0")]
	[Token(Token = "0x4000905")]
	private Matrix4x4 stereoWorldToClipRight; //Field offset: 0x1B0
	[FieldOffset(Offset = "0x1F0")]
	[Token(Token = "0x4000906")]
	private Matrix4x4 worldToCamera; //Field offset: 0x1F0
	[FieldOffset(Offset = "0x230")]
	[Token(Token = "0x4000907")]
	private Vector3 up; //Field offset: 0x230
	[FieldOffset(Offset = "0x23C")]
	[Token(Token = "0x4000908")]
	private Vector3 right; //Field offset: 0x23C
	[FieldOffset(Offset = "0x248")]
	[Token(Token = "0x4000909")]
	private Vector3 transformDirection; //Field offset: 0x248
	[FieldOffset(Offset = "0x254")]
	[Token(Token = "0x400090A")]
	private Vector3 cameraEuler; //Field offset: 0x254
	[FieldOffset(Offset = "0x260")]
	[Token(Token = "0x400090B")]
	private Vector3 velocity; //Field offset: 0x260
	[FieldOffset(Offset = "0x26C")]
	[Token(Token = "0x400090C")]
	private float farPlaneWorldSpaceLength; //Field offset: 0x26C
	[FieldOffset(Offset = "0x270")]
	[Token(Token = "0x400090D")]
	private uint rendererCount; //Field offset: 0x270
	[FieldOffset(Offset = "0x274")]
	[FixedBuffer(typeof(byte), 96)]
	[Token(Token = "0x400090E")]
	internal <m_ShadowCullPlanes>e__FixedBuffer m_ShadowCullPlanes; //Field offset: 0x274
	[FieldOffset(Offset = "0x2D4")]
	[FixedBuffer(typeof(byte), 96)]
	[Token(Token = "0x400090F")]
	internal <m_CameraCullPlanes>e__FixedBuffer m_CameraCullPlanes; //Field offset: 0x2D4
	[FieldOffset(Offset = "0x334")]
	[Token(Token = "0x4000910")]
	private float baseFarDistance; //Field offset: 0x334
	[FieldOffset(Offset = "0x338")]
	[Token(Token = "0x4000911")]
	private Vector3 shadowCullCenter; //Field offset: 0x338
	[FieldOffset(Offset = "0x344")]
	[FixedBuffer(typeof(float), 32)]
	[Token(Token = "0x4000912")]
	internal <layerCullDistances>e__FixedBuffer layerCullDistances; //Field offset: 0x344
	[FieldOffset(Offset = "0x3C4")]
	[Token(Token = "0x4000913")]
	private int layerCullSpherical; //Field offset: 0x3C4
	[FieldOffset(Offset = "0x3C8")]
	[Token(Token = "0x4000914")]
	private CoreCameraValues coreCameraValues; //Field offset: 0x3C8
	[FieldOffset(Offset = "0x3D4")]
	[Token(Token = "0x4000915")]
	private uint cameraType; //Field offset: 0x3D4
	[FieldOffset(Offset = "0x3D8")]
	[Token(Token = "0x4000916")]
	private int projectionIsOblique; //Field offset: 0x3D8
	[FieldOffset(Offset = "0x3DC")]
	[Token(Token = "0x4000917")]
	private int isImplicitProjectionMatrix; //Field offset: 0x3DC
	[FieldOffset(Offset = "0x3E0")]
	[Token(Token = "0x4000918")]
	internal bool useInteractiveLightBakingData; //Field offset: 0x3E0

	[Address(RVA = "0x1A61FE8", Offset = "0x1A61FE8", Length = "0x644")]
	[Token(Token = "0x6001169")]
	public override bool Equals(CameraProperties other) { }

	[Address(RVA = "0x1A6262C", Offset = "0x1A6262C", Length = "0xB8")]
	[Token(Token = "0x600116A")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A61F18", Offset = "0x1A61F18", Length = "0xD0")]
	[Token(Token = "0x6001168")]
	public Plane GetCameraCullingPlane(int index) { }

	[Address(RVA = "0x1A626E4", Offset = "0x1A626E4", Length = "0x458")]
	[Token(Token = "0x600116B")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A61E48", Offset = "0x1A61E48", Length = "0xD0")]
	[Token(Token = "0x6001167")]
	public Plane GetShadowCullingPlane(int index) { }

}

