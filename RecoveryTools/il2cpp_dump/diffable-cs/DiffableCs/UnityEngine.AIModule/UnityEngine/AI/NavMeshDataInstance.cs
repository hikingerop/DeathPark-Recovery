namespace UnityEngine.AI;

[Token(Token = "0x2000006")]
public struct NavMeshDataInstance
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000001")]
	private int <id>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000009")]
	internal int id
	{
		[Address(RVA = "0x19CC678", Offset = "0x19CC678", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000027")]
		internal get { } //Length: 8
		[Address(RVA = "0x19CC680", Offset = "0x19CC680", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000028")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700000A")]
	public object owner
	{
		[Address(RVA = "0x19CC700", Offset = "0x19CC700", Length = "0x114")]
		[Token(Token = "0x600002A")]
		 set { } //Length: 276
	}

	[Token(Token = "0x17000008")]
	public bool valid
	{
		[Address(RVA = "0x19CC5EC", Offset = "0x19CC5EC", Length = "0x50")]
		[Token(Token = "0x6000026")]
		 get { } //Length: 80
	}

	[Address(RVA = "0x19CC678", Offset = "0x19CC678", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000027")]
	internal int get_id() { }

	[Address(RVA = "0x19CC5EC", Offset = "0x19CC5EC", Length = "0x50")]
	[Token(Token = "0x6000026")]
	public bool get_valid() { }

	[Address(RVA = "0x19CC688", Offset = "0x19CC688", Length = "0x3C")]
	[Token(Token = "0x6000029")]
	public void Remove() { }

	[Address(RVA = "0x19CC680", Offset = "0x19CC680", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000028")]
	internal void set_id(int value) { }

	[Address(RVA = "0x19CC700", Offset = "0x19CC700", Length = "0x114")]
	[Token(Token = "0x600002A")]
	public void set_owner(object value) { }

}

