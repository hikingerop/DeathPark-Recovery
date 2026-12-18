namespace UnityEngine;

[NativeClass("ContactFilter", "struct ContactFilter;")]
[NativeHeader("Modules/Physics2D/Public/Collider2D.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x2000005")]
public struct ContactFilter2D
{
	[FieldOffset(Offset = "0x0")]
	[NativeName("m_UseTriggers")]
	[Token(Token = "0x4000006")]
	public bool useTriggers; //Field offset: 0x0
	[FieldOffset(Offset = "0x1")]
	[NativeName("m_UseLayerMask")]
	[Token(Token = "0x4000007")]
	public bool useLayerMask; //Field offset: 0x1
	[FieldOffset(Offset = "0x2")]
	[NativeName("m_UseDepth")]
	[Token(Token = "0x4000008")]
	public bool useDepth; //Field offset: 0x2
	[FieldOffset(Offset = "0x3")]
	[NativeName("m_UseOutsideDepth")]
	[Token(Token = "0x4000009")]
	public bool useOutsideDepth; //Field offset: 0x3
	[FieldOffset(Offset = "0x4")]
	[NativeName("m_UseNormalAngle")]
	[Token(Token = "0x400000A")]
	public bool useNormalAngle; //Field offset: 0x4
	[FieldOffset(Offset = "0x5")]
	[NativeName("m_UseOutsideNormalAngle")]
	[Token(Token = "0x400000B")]
	public bool useOutsideNormalAngle; //Field offset: 0x5
	[FieldOffset(Offset = "0x8")]
	[NativeName("m_LayerMask")]
	[Token(Token = "0x400000C")]
	public LayerMask layerMask; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[NativeName("m_MinDepth")]
	[Token(Token = "0x400000D")]
	public float minDepth; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[NativeName("m_MaxDepth")]
	[Token(Token = "0x400000E")]
	public float maxDepth; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[NativeName("m_MinNormalAngle")]
	[Token(Token = "0x400000F")]
	public float minNormalAngle; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[NativeName("m_MaxNormalAngle")]
	[Token(Token = "0x4000010")]
	public float maxNormalAngle; //Field offset: 0x18

	[Address(RVA = "0x1AA749C", Offset = "0x1AA749C", Length = "0x3C")]
	[Token(Token = "0x6000027")]
	private void CheckConsistency() { }

	[Address(RVA = "0x1AA5EB4", Offset = "0x1AA5EB4", Length = "0xFC")]
	[Token(Token = "0x600002A")]
	internal static ContactFilter2D CreateLegacyFilter(int layerMask, float minDepth, float maxDepth) { }

	[Address(RVA = "0x1AA74E8", Offset = "0x1AA74E8", Length = "0x48")]
	[Token(Token = "0x6000029")]
	public void SetDepth(float minDepth, float maxDepth) { }

	[Address(RVA = "0x1AA74D8", Offset = "0x1AA74D8", Length = "0x10")]
	[Token(Token = "0x6000028")]
	public void SetLayerMask(LayerMask layerMask) { }

}

