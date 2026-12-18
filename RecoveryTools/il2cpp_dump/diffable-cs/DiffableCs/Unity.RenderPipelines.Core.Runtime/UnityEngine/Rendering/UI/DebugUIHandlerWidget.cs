namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002C7")]
public class DebugUIHandlerWidget : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[HideInInspector]
	[Token(Token = "0x4000CA8")]
	public Color colorDefault; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	[Token(Token = "0x4000CA9")]
	public Color colorSelected; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000CAA")]
	private DebugUIHandlerWidget <parentUIHandler>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000CAB")]
	private DebugUIHandlerWidget <previousUIHandler>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000CAC")]
	private DebugUIHandlerWidget <nextUIHandler>k__BackingField; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000CAD")]
	protected Widget m_Widget; //Field offset: 0x58

	[Token(Token = "0x17000239")]
	public DebugUIHandlerWidget nextUIHandler
	{
		[Address(RVA = "0x199848C", Offset = "0x199848C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001342")]
		 get { } //Length: 8
		[Address(RVA = "0x1998494", Offset = "0x1998494", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001343")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000237")]
	public DebugUIHandlerWidget parentUIHandler
	{
		[Address(RVA = "0x199846C", Offset = "0x199846C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600133E")]
		 get { } //Length: 8
		[Address(RVA = "0x1998474", Offset = "0x1998474", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600133F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000238")]
	public DebugUIHandlerWidget previousUIHandler
	{
		[Address(RVA = "0x199847C", Offset = "0x199847C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001340")]
		 get { } //Length: 8
		[Address(RVA = "0x1998484", Offset = "0x1998484", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001341")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x198DB54", Offset = "0x198DB54", Length = "0x1C")]
	[Token(Token = "0x600134F")]
	public DebugUIHandlerWidget() { }

	[Address(RVA = "0xF100D0", Offset = "0xF100D0", Length = "0x190")]
	[Token(Token = "0x6001347")]
	protected T CastWidget() { }

	[Address(RVA = "0x199848C", Offset = "0x199848C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001342")]
	public DebugUIHandlerWidget get_nextUIHandler() { }

	[Address(RVA = "0x199846C", Offset = "0x199846C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600133E")]
	public DebugUIHandlerWidget get_parentUIHandler() { }

	[Address(RVA = "0x199847C", Offset = "0x199847C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001340")]
	public DebugUIHandlerWidget get_previousUIHandler() { }

	[Address(RVA = "0x19984A8", Offset = "0x19984A8", Length = "0x8")]
	[Token(Token = "0x6001346")]
	internal Widget GetWidget() { }

	[Address(RVA = "0x198D9A0", Offset = "0x198D9A0", Length = "0x104")]
	[Token(Token = "0x600134E")]
	public override DebugUIHandlerWidget Next() { }

	[Address(RVA = "0x19984BC", Offset = "0x19984BC", Length = "0x4")]
	[Token(Token = "0x600134A")]
	public override void OnAction() { }

	[Address(RVA = "0x19984C4", Offset = "0x19984C4", Length = "0x4")]
	[Token(Token = "0x600134C")]
	public override void OnDecrement(bool fast) { }

	[Address(RVA = "0x19984B8", Offset = "0x19984B8", Length = "0x4")]
	[Token(Token = "0x6001349")]
	public override void OnDeselection() { }

	[Address(RVA = "0x199849C", Offset = "0x199849C", Length = "0x4")]
	[Token(Token = "0x6001344")]
	protected override void OnEnable() { }

	[Address(RVA = "0x19984C0", Offset = "0x19984C0", Length = "0x4")]
	[Token(Token = "0x600134B")]
	public override void OnIncrement(bool fast) { }

	[Address(RVA = "0x19984B0", Offset = "0x19984B0", Length = "0x8")]
	[Token(Token = "0x6001348")]
	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x19984C8", Offset = "0x19984C8", Length = "0xAC")]
	[Token(Token = "0x600134D")]
	public override DebugUIHandlerWidget Previous() { }

	[Address(RVA = "0x1998494", Offset = "0x1998494", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001343")]
	public void set_nextUIHandler(DebugUIHandlerWidget value) { }

	[Address(RVA = "0x1998474", Offset = "0x1998474", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600133F")]
	public void set_parentUIHandler(DebugUIHandlerWidget value) { }

	[Address(RVA = "0x1998484", Offset = "0x1998484", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001341")]
	public void set_previousUIHandler(DebugUIHandlerWidget value) { }

	[Address(RVA = "0x19984A0", Offset = "0x19984A0", Length = "0x8")]
	[Token(Token = "0x6001345")]
	internal override void SetWidget(Widget widget) { }

}

