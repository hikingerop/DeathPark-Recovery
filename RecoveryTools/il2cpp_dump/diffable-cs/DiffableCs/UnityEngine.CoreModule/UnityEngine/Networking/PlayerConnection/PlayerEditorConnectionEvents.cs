namespace UnityEngine.Networking.PlayerConnection;

[Token(Token = "0x200029B")]
internal class PlayerEditorConnectionEvents
{
	[Token(Token = "0x200029D")]
	internal class ConnectionChangeEvent : UnityEvent<Int32>
	{

		[Address(RVA = "0x1A48DE4", Offset = "0x1A48DE4", Length = "0x48")]
		[Token(Token = "0x6000DBE")]
		public ConnectionChangeEvent() { }

	}

	[Token(Token = "0x200029C")]
	internal class MessageEvent : UnityEvent<MessageEventArgs>
	{

		[Address(RVA = "0x1A48D9C", Offset = "0x1A48D9C", Length = "0x48")]
		[Token(Token = "0x6000DBD")]
		public MessageEvent() { }

	}

	[Token(Token = "0x200029E")]
	internal class MessageTypeSubscribers
	{
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		[Token(Token = "0x40006FA")]
		private string m_messageTypeId; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006FB")]
		public int subscriberCount; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40006FC")]
		public MessageEvent messageCallback; //Field offset: 0x20

		[Token(Token = "0x1700024E")]
		public Guid MessageTypeId
		{
			[Address(RVA = "0x1A48938", Offset = "0x1A48938", Length = "0x2C")]
			[Token(Token = "0x6000DBF")]
			 get { } //Length: 44
			[Address(RVA = "0x1A48D70", Offset = "0x1A48D70", Length = "0x2C")]
			[Token(Token = "0x6000DC0")]
			 set { } //Length: 44
		}

		[Address(RVA = "0x1A48D10", Offset = "0x1A48D10", Length = "0x60")]
		[Token(Token = "0x6000DC1")]
		public MessageTypeSubscribers() { }

		[Address(RVA = "0x1A48938", Offset = "0x1A48938", Length = "0x2C")]
		[Token(Token = "0x6000DBF")]
		public Guid get_MessageTypeId() { }

		[Address(RVA = "0x1A48D70", Offset = "0x1A48D70", Length = "0x2C")]
		[Token(Token = "0x6000DC0")]
		public void set_MessageTypeId(Guid value) { }

	}

	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x40006F6")]
	private List<MessageTypeSubscribers> m_MessageTypeSubscribers; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006F7")]
	private Dictionary<Guid, MessageTypeSubscribers> m_SubscriberLookup; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40006F8")]
	public ConnectionChangeEvent connectionEvent; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40006F9")]
	public ConnectionChangeEvent disconnectionEvent; //Field offset: 0x28

	[Token(Token = "0x1700024D")]
	public IReadOnlyList<MessageTypeSubscribers> messageTypeSubscribers
	{
		[Address(RVA = "0x1A489B8", Offset = "0x1A489B8", Length = "0x8")]
		[Token(Token = "0x6000DB7")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A48838", Offset = "0x1A48838", Length = "0xB8")]
	[Token(Token = "0x6000DBC")]
	public PlayerEditorConnectionEvents() { }

	[Address(RVA = "0x1A476F4", Offset = "0x1A476F4", Length = "0x164")]
	[Token(Token = "0x6000DBA")]
	public UnityEvent<MessageEventArgs> AddAndCreate(Guid messageId) { }

	[Address(RVA = "0x1A489C0", Offset = "0x1A489C0", Length = "0x350")]
	[Token(Token = "0x6000DB8")]
	private void BuildLookup() { }

	[Address(RVA = "0x1A489B8", Offset = "0x1A489B8", Length = "0x8")]
	[Token(Token = "0x6000DB7")]
	public IReadOnlyList<MessageTypeSubscribers> get_messageTypeSubscribers() { }

	[Address(RVA = "0x1A484E0", Offset = "0x1A484E0", Length = "0x174")]
	[Token(Token = "0x6000DB9")]
	public void InvokeMessageIdSubscribers(Guid messageId, Byte[] data, int playerId) { }

	[Address(RVA = "0x1A47A04", Offset = "0x1A47A04", Length = "0x12C")]
	[Token(Token = "0x6000DBB")]
	public void UnregisterManagedCallback(Guid messageId, UnityAction<MessageEventArgs> callback) { }

}

