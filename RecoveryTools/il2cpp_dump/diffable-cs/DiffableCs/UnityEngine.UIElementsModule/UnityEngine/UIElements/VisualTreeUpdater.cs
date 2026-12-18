namespace UnityEngine.UIElements;

[Token(Token = "0x2000505")]
internal sealed class VisualTreeUpdater : IDisposable
{
	[DefaultMember("Item")]
	[Token(Token = "0x2000506")]
	private class UpdaterArray
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400108A")]
		private IVisualTreeUpdater[] m_VisualTreeUpdaters; //Field offset: 0x10

		[Token(Token = "0x1700096D")]
		public IVisualTreeUpdater Item
		{
			[Address(RVA = "0x1BC2230", Offset = "0x1BC2230", Length = "0x30")]
			[Token(Token = "0x6002424")]
			 get { } //Length: 48
			[Address(RVA = "0x1BC2498", Offset = "0x1BC2498", Length = "0x64")]
			[Token(Token = "0x6002423")]
			 set { } //Length: 100
		}

		[Token(Token = "0x1700096E")]
		public IVisualTreeUpdater Item
		{
			[Address(RVA = "0x1BC1F94", Offset = "0x1BC1F94", Length = "0x30")]
			[Token(Token = "0x6002425")]
			 get { } //Length: 48
		}

		[Address(RVA = "0x1BC1D30", Offset = "0x1BC1D30", Length = "0x5C")]
		[Token(Token = "0x6002422")]
		public UpdaterArray() { }

		[Address(RVA = "0x1BC2230", Offset = "0x1BC2230", Length = "0x30")]
		[Token(Token = "0x6002424")]
		public IVisualTreeUpdater get_Item(VisualTreeUpdatePhase phase) { }

		[Address(RVA = "0x1BC1F94", Offset = "0x1BC1F94", Length = "0x30")]
		[Token(Token = "0x6002425")]
		public IVisualTreeUpdater get_Item(int index) { }

		[Address(RVA = "0x1BC2498", Offset = "0x1BC2498", Length = "0x64")]
		[Token(Token = "0x6002423")]
		public void set_Item(VisualTreeUpdatePhase phase, IVisualTreeUpdater value) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001088")]
	private BaseVisualElementPanel m_Panel; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001089")]
	private UpdaterArray m_UpdaterArray; //Field offset: 0x18

	[Address(RVA = "0x1BC1CBC", Offset = "0x1BC1CBC", Length = "0x74")]
	[Token(Token = "0x600241A")]
	public VisualTreeUpdater(BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1BC1EC8", Offset = "0x1BC1EC8", Length = "0xCC")]
	[Token(Token = "0x600241B")]
	public override void Dispose() { }

	[Address(RVA = "0x1BC24FC", Offset = "0x1BC24FC", Length = "0x14")]
	[Token(Token = "0x6002420")]
	public IVisualTreeUpdater GetUpdater(VisualTreeUpdatePhase phase) { }

	[Address(RVA = "0x1BC2260", Offset = "0x1BC2260", Length = "0xE8")]
	[Token(Token = "0x600241D")]
	public void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	[Address(RVA = "0x1BC1D8C", Offset = "0x1BC1D8C", Length = "0x13C")]
	[Token(Token = "0x6002421")]
	private void SetDefaultUpdaters() { }

	[Address(RVA = "0x1BC2348", Offset = "0x1BC2348", Length = "0x150")]
	[Token(Token = "0x600241E")]
	public void SetUpdater(IVisualTreeUpdater updater, VisualTreeUpdatePhase phase) { }

	[Address(RVA = "0xF5F228", Offset = "0xF5F228", Length = "0x230")]
	[Token(Token = "0x600241F")]
	public void SetUpdater(VisualTreeUpdatePhase phase) { }

	[Address(RVA = "0x1BC1FC4", Offset = "0x1BC1FC4", Length = "0x26C")]
	[Token(Token = "0x600241C")]
	public void UpdateVisualTreePhase(VisualTreeUpdatePhase phase) { }

}

