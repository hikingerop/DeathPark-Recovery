namespace UnityEngine.AI;

[NativeHeader("Modules/AI/Public/NavMeshBindingTypes.h")]
[Token(Token = "0x200000D")]
[UsedByNativeCode]
public struct NavMeshBuildSource
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000015")]
	private Matrix4x4 m_Transform; //Field offset: 0x0
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000016")]
	private Vector3 m_Size; //Field offset: 0x40
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000017")]
	private NavMeshBuildSourceShape m_Shape; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000018")]
	private int m_Area; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000019")]
	private int m_InstanceID; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400001A")]
	private int m_ComponentID; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400001B")]
	private int m_GenerateLinks; //Field offset: 0x5C

	[Token(Token = "0x17000016")]
	public int area
	{
		[Address(RVA = "0x19CD114", Offset = "0x19CD114", Length = "0x8")]
		[Token(Token = "0x6000053")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000018")]
	public Component component
	{
		[Address(RVA = "0x19CD190", Offset = "0x19CD190", Length = "0x8")]
		[Token(Token = "0x6000055")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	public NavMeshBuildSourceShape shape
	{
		[Address(RVA = "0x19CD104", Offset = "0x19CD104", Length = "0x8")]
		[Token(Token = "0x6000051")]
		 get { } //Length: 8
		[Address(RVA = "0x19CD10C", Offset = "0x19CD10C", Length = "0x8")]
		[Token(Token = "0x6000052")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000014")]
	public Vector3 size
	{
		[Address(RVA = "0x19CD0EC", Offset = "0x19CD0EC", Length = "0xC")]
		[Token(Token = "0x600004F")]
		 get { } //Length: 12
		[Address(RVA = "0x19CD0F8", Offset = "0x19CD0F8", Length = "0xC")]
		[Token(Token = "0x6000050")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000017")]
	public object sourceObject
	{
		[Address(RVA = "0x19CD11C", Offset = "0x19CD11C", Length = "0x8")]
		[Token(Token = "0x6000054")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000013")]
	public Matrix4x4 transform
	{
		[Address(RVA = "0x19CD0C4", Offset = "0x19CD0C4", Length = "0x14")]
		[Token(Token = "0x600004D")]
		 get { } //Length: 20
		[Address(RVA = "0x19CD0D8", Offset = "0x19CD0D8", Length = "0x14")]
		[Token(Token = "0x600004E")]
		 set { } //Length: 20
	}

	[Address(RVA = "0x19CD190", Offset = "0x19CD190", Length = "0x8")]
	[Token(Token = "0x6000055")]
	public Component get_component() { }

	[Address(RVA = "0x19CD104", Offset = "0x19CD104", Length = "0x8")]
	[Token(Token = "0x6000051")]
	public NavMeshBuildSourceShape get_shape() { }

	[Address(RVA = "0x19CD0EC", Offset = "0x19CD0EC", Length = "0xC")]
	[Token(Token = "0x600004F")]
	public Vector3 get_size() { }

	[Address(RVA = "0x19CD11C", Offset = "0x19CD11C", Length = "0x8")]
	[Token(Token = "0x6000054")]
	public object get_sourceObject() { }

	[Address(RVA = "0x19CD0C4", Offset = "0x19CD0C4", Length = "0x14")]
	[Token(Token = "0x600004D")]
	public Matrix4x4 get_transform() { }

	[Address(RVA = "0x19CD198", Offset = "0x19CD198", Length = "0x6C")]
	[StaticAccessor("NavMeshBuildSource", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000056")]
	private static Component InternalGetComponent(int instanceID) { }

	[Address(RVA = "0x19CD204", Offset = "0x19CD204", Length = "0x3C")]
	[Token(Token = "0x6000058")]
	private static IntPtr InternalGetComponent_Injected(int instanceID) { }

	[Address(RVA = "0x19CD124", Offset = "0x19CD124", Length = "0x6C")]
	[StaticAccessor("NavMeshBuildSource", StaticAccessorType::DoubleColon (2))]
	[Token(Token = "0x6000057")]
	private static object InternalGetObject(int instanceID) { }

	[Address(RVA = "0x19CD240", Offset = "0x19CD240", Length = "0x3C")]
	[Token(Token = "0x6000059")]
	private static IntPtr InternalGetObject_Injected(int instanceID) { }

	[Address(RVA = "0x19CD114", Offset = "0x19CD114", Length = "0x8")]
	[Token(Token = "0x6000053")]
	public void set_area(int value) { }

	[Address(RVA = "0x19CD10C", Offset = "0x19CD10C", Length = "0x8")]
	[Token(Token = "0x6000052")]
	public void set_shape(NavMeshBuildSourceShape value) { }

	[Address(RVA = "0x19CD0F8", Offset = "0x19CD0F8", Length = "0xC")]
	[Token(Token = "0x6000050")]
	public void set_size(Vector3 value) { }

	[Address(RVA = "0x19CD0D8", Offset = "0x19CD0D8", Length = "0x14")]
	[Token(Token = "0x600004E")]
	public void set_transform(Matrix4x4 value) { }

}

