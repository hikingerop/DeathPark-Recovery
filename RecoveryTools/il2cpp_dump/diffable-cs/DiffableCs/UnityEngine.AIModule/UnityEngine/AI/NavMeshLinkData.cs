namespace UnityEngine.AI;

[Token(Token = "0x2000007")]
public struct NavMeshLinkData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000002")]
	private Vector3 m_StartPosition; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000003")]
	private Vector3 m_EndPosition; //Field offset: 0xC
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000004")]
	private float m_CostModifier; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000005")]
	private int m_Bidirectional; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000006")]
	private float m_Width; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000007")]
	private int m_Area; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000008")]
	private int m_AgentTypeID; //Field offset: 0x28

	[Token(Token = "0x17000011")]
	public int agentTypeID
	{
		[Address(RVA = "0x19CC894", Offset = "0x19CC894", Length = "0x8")]
		[Token(Token = "0x6000031")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000010")]
	public int area
	{
		[Address(RVA = "0x19CC88C", Offset = "0x19CC88C", Length = "0x8")]
		[Token(Token = "0x6000030")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000E")]
	public bool bidirectional
	{
		[Address(RVA = "0x19CC878", Offset = "0x19CC878", Length = "0xC")]
		[Token(Token = "0x600002E")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700000D")]
	public float costModifier
	{
		[Address(RVA = "0x19CC870", Offset = "0x19CC870", Length = "0x8")]
		[Token(Token = "0x600002D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700000C")]
	public Vector3 endPosition
	{
		[Address(RVA = "0x19CC864", Offset = "0x19CC864", Length = "0xC")]
		[Token(Token = "0x600002C")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700000B")]
	public Vector3 startPosition
	{
		[Address(RVA = "0x19CC858", Offset = "0x19CC858", Length = "0xC")]
		[Token(Token = "0x600002B")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700000F")]
	public float width
	{
		[Address(RVA = "0x19CC884", Offset = "0x19CC884", Length = "0x8")]
		[Token(Token = "0x600002F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x19CC894", Offset = "0x19CC894", Length = "0x8")]
	[Token(Token = "0x6000031")]
	public void set_agentTypeID(int value) { }

	[Address(RVA = "0x19CC88C", Offset = "0x19CC88C", Length = "0x8")]
	[Token(Token = "0x6000030")]
	public void set_area(int value) { }

	[Address(RVA = "0x19CC878", Offset = "0x19CC878", Length = "0xC")]
	[Token(Token = "0x600002E")]
	public void set_bidirectional(bool value) { }

	[Address(RVA = "0x19CC870", Offset = "0x19CC870", Length = "0x8")]
	[Token(Token = "0x600002D")]
	public void set_costModifier(float value) { }

	[Address(RVA = "0x19CC864", Offset = "0x19CC864", Length = "0xC")]
	[Token(Token = "0x600002C")]
	public void set_endPosition(Vector3 value) { }

	[Address(RVA = "0x19CC858", Offset = "0x19CC858", Length = "0xC")]
	[Token(Token = "0x600002B")]
	public void set_startPosition(Vector3 value) { }

	[Address(RVA = "0x19CC884", Offset = "0x19CC884", Length = "0x8")]
	[Token(Token = "0x600002F")]
	public void set_width(float value) { }

}

