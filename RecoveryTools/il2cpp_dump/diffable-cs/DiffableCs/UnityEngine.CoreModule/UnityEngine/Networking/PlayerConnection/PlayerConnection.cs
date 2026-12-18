namespace UnityEngine.Networking.PlayerConnection;

[Token(Token = "0x2000297")]
public class PlayerConnection : ScriptableObject
{
	[CompilerGenerated]
	[Token(Token = "0x2000298")]
	private sealed class <>c__DisplayClass12_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006F3")]
		public Guid messageId; //Field offset: 0x10

		[Address(RVA = "0x1A476EC", Offset = "0x1A476EC", Length = "0x8")]
		[Token(Token = "0x6000DB1")]
		public <>c__DisplayClass12_0() { }

		[Address(RVA = "0x1A488F0", Offset = "0x1A488F0", Length = "0x48")]
		[Token(Token = "0x6000DB2")]
		internal bool <Register>b__0(MessageTypeSubscribers x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000299")]
	private sealed class <>c__DisplayClass13_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006F4")]
		public Guid messageId; //Field offset: 0x10

		[Address(RVA = "0x1A479FC", Offset = "0x1A479FC", Length = "0x8")]
		[Token(Token = "0x6000DB3")]
		public <>c__DisplayClass13_0() { }

		[Address(RVA = "0x1A48964", Offset = "0x1A48964", Length = "0x48")]
		[Token(Token = "0x6000DB4")]
		internal bool <Unregister>b__0(MessageTypeSubscribers x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200029A")]
	private sealed class <>c__DisplayClass20_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40006F5")]
		public bool msgReceived; //Field offset: 0x10

		[Address(RVA = "0x1A48324", Offset = "0x1A48324", Length = "0x8")]
		[Token(Token = "0x6000DB5")]
		public <>c__DisplayClass20_0() { }

		[Address(RVA = "0x1A489AC", Offset = "0x1A489AC", Length = "0xC")]
		[Token(Token = "0x6000DB6")]
		internal void <BlockUntilRecvMsg>b__0(MessageEventArgs args) { }

	}

	[Token(Token = "0x40006EE")]
	internal static IPlayerEditorConnectionNative connectionNative; //Field offset: 0x0
	[Token(Token = "0x40006F2")]
	private static PlayerConnection s_Instance; //Field offset: 0x8
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x40006EF")]
	private PlayerEditorConnectionEvents m_PlayerEditorConnectionEvents; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x40006F0")]
	private List<Int32> m_connectedPlayers; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006F1")]
	private bool m_IsInitilized; //Field offset: 0x28

	[Token(Token = "0x1700024B")]
	public static PlayerConnection instance
	{
		[Address(RVA = "0x1A471C0", Offset = "0x1A471C0", Length = "0x98")]
		[Token(Token = "0x6000D9E")]
		 get { } //Length: 152
	}

	[Token(Token = "0x1700024C")]
	public bool isConnected
	{
		[Address(RVA = "0x1A472DC", Offset = "0x1A472DC", Length = "0x9C")]
		[Token(Token = "0x6000D9F")]
		 get { } //Length: 156
	}

	[Address(RVA = "0x1A48794", Offset = "0x1A48794", Length = "0xA4")]
	[Token(Token = "0x6000DB0")]
	public PlayerConnection() { }

	[Address(RVA = "0x1A480F4", Offset = "0x1A480F4", Length = "0x230")]
	[Token(Token = "0x6000DAB")]
	public bool BlockUntilRecvMsg(Guid messageId, int timeout) { }

	[Address(RVA = "0x1A48654", Offset = "0x1A48654", Length = "0xA0")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000DAE")]
	private static void ConnectedCallbackInternal(int playerId) { }

	[Address(RVA = "0x1A47258", Offset = "0x1A47258", Length = "0x84")]
	[Token(Token = "0x6000DA0")]
	private static PlayerConnection CreateInstance() { }

	[Address(RVA = "0x1A4832C", Offset = "0x1A4832C", Length = "0x9C")]
	[Token(Token = "0x6000DAC")]
	public override void DisconnectAll() { }

	[Address(RVA = "0x1A486F4", Offset = "0x1A486F4", Length = "0xA0")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000DAF")]
	private static void DisconnectedCallback(int playerId) { }

	[Address(RVA = "0x1A471C0", Offset = "0x1A471C0", Length = "0x98")]
	[Token(Token = "0x6000D9E")]
	public static PlayerConnection get_instance() { }

	[Address(RVA = "0x1A472DC", Offset = "0x1A472DC", Length = "0x9C")]
	[Token(Token = "0x6000D9F")]
	public bool get_isConnected() { }

	[Address(RVA = "0x1A47378", Offset = "0x1A47378", Length = "0x78")]
	[Token(Token = "0x6000DA2")]
	private IPlayerEditorConnectionNative GetConnectionNativeApi() { }

	[Address(RVA = "0x1A483C8", Offset = "0x1A483C8", Length = "0x118")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000DAD")]
	private static void MessageCallbackInternal(IntPtr data, ulong size, ulong guid, string messageId) { }

	[Address(RVA = "0x1A473F0", Offset = "0x1A473F0", Length = "0xC0")]
	[Token(Token = "0x6000DA1")]
	public void OnEnable() { }

	[Address(RVA = "0x1A474B0", Offset = "0x1A474B0", Length = "0x23C")]
	[Token(Token = "0x6000DA3")]
	public override void Register(Guid messageId, UnityAction<MessageEventArgs> callback) { }

	[Address(RVA = "0x1A47B30", Offset = "0x1A47B30", Length = "0x1F4")]
	[Token(Token = "0x6000DA5")]
	public override void RegisterConnection(UnityAction<Int32> callback) { }

	[Address(RVA = "0x1A47D24", Offset = "0x1A47D24", Length = "0x60")]
	[Token(Token = "0x6000DA6")]
	public override void RegisterDisconnection(UnityAction<Int32> callback) { }

	[Address(RVA = "0x1A47E44", Offset = "0x1A47E44", Length = "0x158")]
	[Token(Token = "0x6000DA9")]
	public override void Send(Guid messageId, Byte[] data) { }

	[Address(RVA = "0x1A47F9C", Offset = "0x1A47F9C", Length = "0x158")]
	[Token(Token = "0x6000DAA")]
	public override bool TrySend(Guid messageId, Byte[] data) { }

	[Address(RVA = "0x1A47858", Offset = "0x1A47858", Length = "0x1A4")]
	[Token(Token = "0x6000DA4")]
	public override void Unregister(Guid messageId, UnityAction<MessageEventArgs> callback) { }

	[Address(RVA = "0x1A47D84", Offset = "0x1A47D84", Length = "0x60")]
	[Token(Token = "0x6000DA7")]
	public override void UnregisterConnection(UnityAction<Int32> callback) { }

	[Address(RVA = "0x1A47DE4", Offset = "0x1A47DE4", Length = "0x60")]
	[Token(Token = "0x6000DA8")]
	public override void UnregisterDisconnection(UnityAction<Int32> callback) { }

}

