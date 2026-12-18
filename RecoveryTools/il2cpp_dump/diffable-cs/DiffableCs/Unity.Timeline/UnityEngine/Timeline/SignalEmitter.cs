namespace UnityEngine.Timeline;

[CustomStyle("SignalEmitter")]
[ExcludeFromPreset]
[Token(Token = "0x2000049")]
public class SignalEmitter : Marker, INotification, INotificationOptionProvider
{
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x400012F")]
	private bool m_Retroactive; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[SerializeField]
	[Token(Token = "0x4000130")]
	private bool m_EmitOnce; //Field offset: 0x29
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000131")]
	private SignalAsset m_Asset; //Field offset: 0x30

	[Token(Token = "0x170000C2")]
	public SignalAsset asset
	{
		[Address(RVA = "0x19BE9AC", Offset = "0x19BE9AC", Length = "0x8")]
		[Token(Token = "0x600029C")]
		 get { } //Length: 8
		[Address(RVA = "0x19BE9B4", Offset = "0x19BE9B4", Length = "0x8")]
		[Token(Token = "0x600029D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000C1")]
	public bool emitOnce
	{
		[Address(RVA = "0x19BE99C", Offset = "0x19BE99C", Length = "0x8")]
		[Token(Token = "0x600029A")]
		 get { } //Length: 8
		[Address(RVA = "0x19BE9A4", Offset = "0x19BE9A4", Length = "0x8")]
		[Token(Token = "0x600029B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000C0")]
	public bool retroactive
	{
		[Address(RVA = "0x19BE98C", Offset = "0x19BE98C", Length = "0x8")]
		[Token(Token = "0x6000298")]
		 get { } //Length: 8
		[Address(RVA = "0x19BE994", Offset = "0x19BE994", Length = "0x8")]
		[Token(Token = "0x6000299")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000C3")]
	private override PropertyName UnityEngine.Playables.INotification.id
	{
		[Address(RVA = "0x19BE9BC", Offset = "0x19BE9BC", Length = "0xB4")]
		[Token(Token = "0x600029E")]
		private get { } //Length: 180
	}

	[Token(Token = "0x170000C4")]
	private override NotificationFlags UnityEngine.Timeline.INotificationOptionProvider.flags
	{
		[Address(RVA = "0x19BEA70", Offset = "0x19BEA70", Length = "0x1C")]
		[Token(Token = "0x600029F")]
		private get { } //Length: 28
	}

	[Address(RVA = "0x19BEA8C", Offset = "0x19BEA8C", Length = "0x8")]
	[Token(Token = "0x60002A0")]
	public SignalEmitter() { }

	[Address(RVA = "0x19BE9AC", Offset = "0x19BE9AC", Length = "0x8")]
	[Token(Token = "0x600029C")]
	public SignalAsset get_asset() { }

	[Address(RVA = "0x19BE99C", Offset = "0x19BE99C", Length = "0x8")]
	[Token(Token = "0x600029A")]
	public bool get_emitOnce() { }

	[Address(RVA = "0x19BE98C", Offset = "0x19BE98C", Length = "0x8")]
	[Token(Token = "0x6000298")]
	public bool get_retroactive() { }

	[Address(RVA = "0x19BE9B4", Offset = "0x19BE9B4", Length = "0x8")]
	[Token(Token = "0x600029D")]
	public void set_asset(SignalAsset value) { }

	[Address(RVA = "0x19BE9A4", Offset = "0x19BE9A4", Length = "0x8")]
	[Token(Token = "0x600029B")]
	public void set_emitOnce(bool value) { }

	[Address(RVA = "0x19BE994", Offset = "0x19BE994", Length = "0x8")]
	[Token(Token = "0x6000299")]
	public void set_retroactive(bool value) { }

	[Address(RVA = "0x19BE9BC", Offset = "0x19BE9BC", Length = "0xB4")]
	[Token(Token = "0x600029E")]
	private override PropertyName UnityEngine.Playables.INotification.get_id() { }

	[Address(RVA = "0x19BEA70", Offset = "0x19BEA70", Length = "0x1C")]
	[Token(Token = "0x600029F")]
	private override NotificationFlags UnityEngine.Timeline.INotificationOptionProvider.get_flags() { }

}

