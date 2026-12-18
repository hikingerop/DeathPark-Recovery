namespace UnityEngine.UIElements;

[AddComponentMenu("UI Toolkit/Panel Raycaster (UI Toolkit)")]
[Token(Token = "0x2000095")]
public class PanelRaycaster : BaseRaycaster, IRuntimePanelComponent
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002AA")]
	private BaseRuntimePanel m_Panel; //Field offset: 0x28

	[Token(Token = "0x1700018B")]
	public virtual Camera eventCamera
	{
		[Address(RVA = "0x1D02D08", Offset = "0x1D02D08", Length = "0x8")]
		[Token(Token = "0x60005EB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000187")]
	public override IPanel panel
	{
		[Address(RVA = "0x1D025FC", Offset = "0x1D025FC", Length = "0x8")]
		[Token(Token = "0x60005E2")]
		 get { } //Length: 8
		[Address(RVA = "0x1D02604", Offset = "0x1D02604", Length = "0xA4")]
		[Token(Token = "0x60005E3")]
		 set { } //Length: 164
	}

	[Token(Token = "0x1700018A")]
	public virtual int renderOrderPriority
	{
		[Address(RVA = "0x1D02864", Offset = "0x1D02864", Length = "0x74")]
		[Token(Token = "0x60005E9")]
		 get { } //Length: 116
	}

	[Token(Token = "0x17000188")]
	private GameObject selectableGameObject
	{
		[Address(RVA = "0x1D027D0", Offset = "0x1D027D0", Length = "0x18")]
		[Token(Token = "0x60005E7")]
		private get { } //Length: 24
	}

	[Token(Token = "0x17000189")]
	public virtual int sortOrderPriority
	{
		[Address(RVA = "0x1D027E8", Offset = "0x1D027E8", Length = "0x7C")]
		[Token(Token = "0x60005E8")]
		 get { } //Length: 124
	}

	[Address(RVA = "0x1D02D10", Offset = "0x1D02D10", Length = "0x8")]
	[Token(Token = "0x60005EC")]
	public PanelRaycaster() { }

	[Address(RVA = "0x1D02D08", Offset = "0x1D02D08", Length = "0x8")]
	[Token(Token = "0x60005EB")]
	public virtual Camera get_eventCamera() { }

	[Address(RVA = "0x1D025FC", Offset = "0x1D025FC", Length = "0x8")]
	[Token(Token = "0x60005E2")]
	public override IPanel get_panel() { }

	[Address(RVA = "0x1D02864", Offset = "0x1D02864", Length = "0x74")]
	[Token(Token = "0x60005E9")]
	public virtual int get_renderOrderPriority() { }

	[Address(RVA = "0x1D027D0", Offset = "0x1D027D0", Length = "0x18")]
	[Token(Token = "0x60005E7")]
	private GameObject get_selectableGameObject() { }

	[Address(RVA = "0x1D027E8", Offset = "0x1D027E8", Length = "0x7C")]
	[Token(Token = "0x60005E8")]
	public virtual int get_sortOrderPriority() { }

	[Address(RVA = "0x1D027C8", Offset = "0x1D027C8", Length = "0x8")]
	[Token(Token = "0x60005E6")]
	private void OnPanelDestroyed() { }

	[Address(RVA = "0x1D028D8", Offset = "0x1D028D8", Length = "0x430")]
	[Token(Token = "0x60005EA")]
	public virtual void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }

	[Address(RVA = "0x1D02738", Offset = "0x1D02738", Length = "0x90")]
	[Token(Token = "0x60005E4")]
	private void RegisterCallbacks() { }

	[Address(RVA = "0x1D02604", Offset = "0x1D02604", Length = "0xA4")]
	[Token(Token = "0x60005E3")]
	public override void set_panel(IPanel value) { }

	[Address(RVA = "0x1D026A8", Offset = "0x1D026A8", Length = "0x90")]
	[Token(Token = "0x60005E5")]
	private void UnregisterCallbacks() { }

}

