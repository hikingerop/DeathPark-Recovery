namespace UnityEngine.UIElements;

[Token(Token = "0x20004FD")]
internal abstract class BaseVisualTreeHierarchyTrackerUpdater : BaseVisualTreeUpdater
{
	[Token(Token = "0x20004FE")]
	private enum State
	{
		Waiting = 0,
		TrackingAddOrMove = 1,
		TrackingRemove = 2,
	}

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400105C")]
	private State m_State; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400105D")]
	private VisualElement m_CurrentChangeElement; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400105E")]
	private VisualElement m_CurrentChangeParent; //Field offset: 0x38

	[Address(RVA = "0x1BBEF60", Offset = "0x1BBEF60", Length = "0xC")]
	[Token(Token = "0x60023EF")]
	protected BaseVisualTreeHierarchyTrackerUpdater() { }

	[Token(Token = "0x60023E9")]
	protected abstract void OnHierarchyChange(VisualElement ve, HierarchyChangeType type) { }

	[Address(RVA = "0x1BBED04", Offset = "0x1BBED04", Length = "0x2C")]
	[Token(Token = "0x60023EA")]
	public virtual void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	[Address(RVA = "0x1BBEE14", Offset = "0x1BBEE14", Length = "0xB8")]
	[Token(Token = "0x60023ED")]
	private void ProcessAddOrMove(VisualElement ve) { }

	[Address(RVA = "0x1BBED30", Offset = "0x1BBED30", Length = "0x84")]
	[Token(Token = "0x60023EC")]
	private void ProcessNewChange(VisualElement ve) { }

	[Address(RVA = "0x1BBEDB4", Offset = "0x1BBEDB4", Length = "0x60")]
	[Token(Token = "0x60023EE")]
	private void ProcessRemove(VisualElement ve) { }

	[Address(RVA = "0x1BBEECC", Offset = "0x1BBEECC", Length = "0x94")]
	[Token(Token = "0x60023EB")]
	public virtual void Update() { }

}

