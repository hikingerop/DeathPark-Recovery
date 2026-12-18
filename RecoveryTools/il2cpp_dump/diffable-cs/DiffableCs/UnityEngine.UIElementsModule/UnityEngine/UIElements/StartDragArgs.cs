namespace UnityEngine.UIElements;

[Token(Token = "0x200019E")]
public struct StartDragArgs
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40007BA")]
	private readonly string <title>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40007BB")]
	private readonly DragVisualMode <visualMode>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007BC")]
	private Hashtable <genericData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007BD")]
	private IEnumerable<Object> <unityObjectReferences>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007BE")]
	private String[] <assetPaths>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000232")]
	internal String[] assetPaths
	{
		[Address(RVA = "0x1C78430", Offset = "0x1C78430", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000C3A")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C78438", Offset = "0x1C78438", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C3B")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000230")]
	internal Hashtable genericData
	{
		[Address(RVA = "0x1C78410", Offset = "0x1C78410", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000C36")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C78418", Offset = "0x1C78418", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C37")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700022E")]
	public string title
	{
		[Address(RVA = "0x1C78400", Offset = "0x1C78400", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000C34")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000231")]
	internal IEnumerable<Object> unityObjectReferences
	{
		[Address(RVA = "0x1C78420", Offset = "0x1C78420", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000C38")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C78428", Offset = "0x1C78428", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000C39")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700022F")]
	public DragVisualMode visualMode
	{
		[Address(RVA = "0x1C78408", Offset = "0x1C78408", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000C35")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1C783EC", Offset = "0x1C783EC", Length = "0x14")]
	[Token(Token = "0x6000C33")]
	public StartDragArgs(string title, DragVisualMode visualMode) { }

	[Address(RVA = "0x1C78430", Offset = "0x1C78430", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000C3A")]
	internal String[] get_assetPaths() { }

	[Address(RVA = "0x1C78410", Offset = "0x1C78410", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000C36")]
	internal Hashtable get_genericData() { }

	[Address(RVA = "0x1C78400", Offset = "0x1C78400", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000C34")]
	public string get_title() { }

	[Address(RVA = "0x1C78420", Offset = "0x1C78420", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000C38")]
	internal IEnumerable<Object> get_unityObjectReferences() { }

	[Address(RVA = "0x1C78408", Offset = "0x1C78408", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000C35")]
	public DragVisualMode get_visualMode() { }

	[Address(RVA = "0x1C78438", Offset = "0x1C78438", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C3B")]
	private void set_assetPaths(String[] value) { }

	[Address(RVA = "0x1C78418", Offset = "0x1C78418", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C37")]
	private void set_genericData(Hashtable value) { }

	[Address(RVA = "0x1C78428", Offset = "0x1C78428", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000C39")]
	private void set_unityObjectReferences(IEnumerable<Object> value) { }

	[Address(RVA = "0x1C78440", Offset = "0x1C78440", Length = "0x90")]
	[Token(Token = "0x6000C3C")]
	public void SetGenericData(string key, object data) { }

}

