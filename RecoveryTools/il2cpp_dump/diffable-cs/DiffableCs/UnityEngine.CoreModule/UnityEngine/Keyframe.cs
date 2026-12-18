namespace UnityEngine;

[RequiredByNativeCode]
[Token(Token = "0x2000082")]
public struct Keyframe
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000128")]
	private float m_Time; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000129")]
	private float m_Value; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400012A")]
	private float m_InTangent; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x400012B")]
	private float m_OutTangent; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400012C")]
	private int m_WeightedMode; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400012D")]
	private float m_InWeight; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400012E")]
	private float m_OutWeight; //Field offset: 0x18

	[Token(Token = "0x17000037")]
	public float inTangent
	{
		[Address(RVA = "0x19F26A0", Offset = "0x19F26A0", Length = "0x8")]
		[Token(Token = "0x6000176")]
		 get { } //Length: 8
		[Address(RVA = "0x19F26A8", Offset = "0x19F26A8", Length = "0x8")]
		[Token(Token = "0x6000177")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000039")]
	public float inWeight
	{
		[Address(RVA = "0x19F26C0", Offset = "0x19F26C0", Length = "0x8")]
		[Token(Token = "0x600017A")]
		 get { } //Length: 8
		[Address(RVA = "0x19F26C8", Offset = "0x19F26C8", Length = "0x8")]
		[Token(Token = "0x600017B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000038")]
	public float outTangent
	{
		[Address(RVA = "0x19F26B0", Offset = "0x19F26B0", Length = "0x8")]
		[Token(Token = "0x6000178")]
		 get { } //Length: 8
		[Address(RVA = "0x19F26B8", Offset = "0x19F26B8", Length = "0x8")]
		[Token(Token = "0x6000179")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700003A")]
	public float outWeight
	{
		[Address(RVA = "0x19F26D0", Offset = "0x19F26D0", Length = "0x8")]
		[Token(Token = "0x600017C")]
		 get { } //Length: 8
		[Address(RVA = "0x19F26D8", Offset = "0x19F26D8", Length = "0x8")]
		[Token(Token = "0x600017D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000035")]
	public float time
	{
		[Address(RVA = "0x19F2680", Offset = "0x19F2680", Length = "0x8")]
		[Token(Token = "0x6000172")]
		 get { } //Length: 8
		[Address(RVA = "0x19F2688", Offset = "0x19F2688", Length = "0x8")]
		[Token(Token = "0x6000173")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000036")]
	public float value
	{
		[Address(RVA = "0x19F2690", Offset = "0x19F2690", Length = "0x8")]
		[Token(Token = "0x6000174")]
		 get { } //Length: 8
		[Address(RVA = "0x19F2698", Offset = "0x19F2698", Length = "0x8")]
		[Token(Token = "0x6000175")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700003B")]
	public WeightedMode weightedMode
	{
		[Address(RVA = "0x19F26E0", Offset = "0x19F26E0", Length = "0x8")]
		[Token(Token = "0x600017E")]
		 get { } //Length: 8
		[Address(RVA = "0x19F26E8", Offset = "0x19F26E8", Length = "0x8")]
		[Token(Token = "0x600017F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x19F265C", Offset = "0x19F265C", Length = "0x10")]
	[Token(Token = "0x6000170")]
	public Keyframe(float time, float value) { }

	[Address(RVA = "0x19F266C", Offset = "0x19F266C", Length = "0x14")]
	[Token(Token = "0x6000171")]
	public Keyframe(float time, float value, float inTangent, float outTangent) { }

	[Address(RVA = "0x19F26A0", Offset = "0x19F26A0", Length = "0x8")]
	[Token(Token = "0x6000176")]
	public float get_inTangent() { }

	[Address(RVA = "0x19F26C0", Offset = "0x19F26C0", Length = "0x8")]
	[Token(Token = "0x600017A")]
	public float get_inWeight() { }

	[Address(RVA = "0x19F26B0", Offset = "0x19F26B0", Length = "0x8")]
	[Token(Token = "0x6000178")]
	public float get_outTangent() { }

	[Address(RVA = "0x19F26D0", Offset = "0x19F26D0", Length = "0x8")]
	[Token(Token = "0x600017C")]
	public float get_outWeight() { }

	[Address(RVA = "0x19F2680", Offset = "0x19F2680", Length = "0x8")]
	[Token(Token = "0x6000172")]
	public float get_time() { }

	[Address(RVA = "0x19F2690", Offset = "0x19F2690", Length = "0x8")]
	[Token(Token = "0x6000174")]
	public float get_value() { }

	[Address(RVA = "0x19F26E0", Offset = "0x19F26E0", Length = "0x8")]
	[Token(Token = "0x600017E")]
	public WeightedMode get_weightedMode() { }

	[Address(RVA = "0x19F26A8", Offset = "0x19F26A8", Length = "0x8")]
	[Token(Token = "0x6000177")]
	public void set_inTangent(float value) { }

	[Address(RVA = "0x19F26C8", Offset = "0x19F26C8", Length = "0x8")]
	[Token(Token = "0x600017B")]
	public void set_inWeight(float value) { }

	[Address(RVA = "0x19F26B8", Offset = "0x19F26B8", Length = "0x8")]
	[Token(Token = "0x6000179")]
	public void set_outTangent(float value) { }

	[Address(RVA = "0x19F26D8", Offset = "0x19F26D8", Length = "0x8")]
	[Token(Token = "0x600017D")]
	public void set_outWeight(float value) { }

	[Address(RVA = "0x19F2688", Offset = "0x19F2688", Length = "0x8")]
	[Token(Token = "0x6000173")]
	public void set_time(float value) { }

	[Address(RVA = "0x19F2698", Offset = "0x19F2698", Length = "0x8")]
	[Token(Token = "0x6000175")]
	public void set_value(float value) { }

	[Address(RVA = "0x19F26E8", Offset = "0x19F26E8", Length = "0x8")]
	[Token(Token = "0x600017F")]
	public void set_weightedMode(WeightedMode value) { }

}

