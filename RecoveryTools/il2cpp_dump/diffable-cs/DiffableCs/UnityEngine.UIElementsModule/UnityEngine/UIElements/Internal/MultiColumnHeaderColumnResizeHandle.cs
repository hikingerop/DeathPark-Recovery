namespace UnityEngine.UIElements.Internal;

[Token(Token = "0x200060B")]
internal class MultiColumnHeaderColumnResizeHandle : VisualElement
{
	[Token(Token = "0x400165D")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x400165E")]
	public static readonly string dragAreaUssClassName; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x4A8")]
	[Token(Token = "0x400165F")]
	private readonly VisualElement <dragArea>k__BackingField; //Field offset: 0x4A8

	[Token(Token = "0x17000AE0")]
	public VisualElement dragArea
	{
		[Address(RVA = "0x1C1935C", Offset = "0x1C1935C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002A47")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1C19364", Offset = "0x1C19364", Length = "0xD8")]
	[Token(Token = "0x6002A49")]
	private static MultiColumnHeaderColumnResizeHandle() { }

	[Address(RVA = "0x1C144B4", Offset = "0x1C144B4", Length = "0x104")]
	[Token(Token = "0x6002A48")]
	public MultiColumnHeaderColumnResizeHandle() { }

	[Address(RVA = "0x1C1935C", Offset = "0x1C1935C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002A47")]
	public VisualElement get_dragArea() { }

}

