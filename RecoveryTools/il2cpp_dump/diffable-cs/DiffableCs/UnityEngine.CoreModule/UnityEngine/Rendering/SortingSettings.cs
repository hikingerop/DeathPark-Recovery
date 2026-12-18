namespace UnityEngine.Rendering;

[Token(Token = "0x2000337")]
public struct SortingSettings : IEquatable<SortingSettings>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009E8")]
	private Matrix4x4 m_WorldToCameraMatrix; //Field offset: 0x0
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40009E9")]
	private Vector3 m_CameraPosition; //Field offset: 0x40
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x40009EA")]
	private Vector3 m_CustomAxis; //Field offset: 0x4C
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40009EB")]
	private SortingCriteria m_Criteria; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40009EC")]
	private DistanceMetric m_DistanceMetric; //Field offset: 0x5C

	[Token(Token = "0x170002CB")]
	public SortingCriteria criteria
	{
		[Address(RVA = "0x1A695DC", Offset = "0x1A695DC", Length = "0x8")]
		[Token(Token = "0x600122E")]
		 get { } //Length: 8
		[Address(RVA = "0x1A695E4", Offset = "0x1A695E4", Length = "0x8")]
		[Token(Token = "0x600122F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A69578", Offset = "0x1A69578", Length = "0x64")]
	[Token(Token = "0x600122D")]
	public SortingSettings(Camera camera) { }

	[Address(RVA = "0x1A63D00", Offset = "0x1A63D00", Length = "0xCC")]
	[Token(Token = "0x6001230")]
	public override bool Equals(SortingSettings other) { }

	[Address(RVA = "0x1A695EC", Offset = "0x1A695EC", Length = "0x90")]
	[Token(Token = "0x6001231")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A695DC", Offset = "0x1A695DC", Length = "0x8")]
	[Token(Token = "0x600122E")]
	public SortingCriteria get_criteria() { }

	[Address(RVA = "0x1A63F20", Offset = "0x1A63F20", Length = "0xBC")]
	[Token(Token = "0x6001232")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A695E4", Offset = "0x1A695E4", Length = "0x8")]
	[Token(Token = "0x600122F")]
	public void set_criteria(SortingCriteria value) { }

}

