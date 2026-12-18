namespace UnityEngine.Timeline;

[Token(Token = "0x200004A")]
public class SignalReceiver : MonoBehaviour, INotificationReceiver
{
	[Token(Token = "0x200004B")]
	private class EventKeyValue
	{
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		[Token(Token = "0x4000133")]
		private List<SignalAsset> m_Signals; //Field offset: 0x10
		[CustomSignalEventDrawer]
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		[Token(Token = "0x4000134")]
		private List<UnityEvent> m_Events; //Field offset: 0x18

		[Token(Token = "0x170000C6")]
		public List<UnityEvent> events
		{
			[Address(RVA = "0x19BF7AC", Offset = "0x19BF7AC", Length = "0x8")]
			[Token(Token = "0x60002B4")]
			 get { } //Length: 8
		}

		[Token(Token = "0x170000C5")]
		public List<SignalAsset> signals
		{
			[Address(RVA = "0x19BF7A4", Offset = "0x19BF7A4", Length = "0x8")]
			[Token(Token = "0x60002B3")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x19BF6E0", Offset = "0x19BF6E0", Length = "0xC4")]
		[Token(Token = "0x60002B5")]
		public EventKeyValue() { }

		[Address(RVA = "0x19BEDA8", Offset = "0x19BEDA8", Length = "0x8C")]
		[Token(Token = "0x60002B0")]
		public void Append(SignalAsset key, UnityEvent value) { }

		[Address(RVA = "0x19BF7AC", Offset = "0x19BF7AC", Length = "0x8")]
		[Token(Token = "0x60002B4")]
		public List<UnityEvent> get_events() { }

		[Address(RVA = "0x19BF7A4", Offset = "0x19BF7A4", Length = "0x8")]
		[Token(Token = "0x60002B3")]
		public List<SignalAsset> get_signals() { }

		[Address(RVA = "0x19BF398", Offset = "0x19BF398", Length = "0x94")]
		[Token(Token = "0x60002B1")]
		public void Remove(int idx) { }

		[Address(RVA = "0x19BEF5C", Offset = "0x19BEF5C", Length = "0xC0")]
		[Token(Token = "0x60002B2")]
		public void Remove(SignalAsset key) { }

		[Address(RVA = "0x19BEBB8", Offset = "0x19BEBB8", Length = "0xB8")]
		[Token(Token = "0x60002AF")]
		public bool TryGetValue(SignalAsset key, out UnityEvent value) { }

	}

	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000132")]
	private EventKeyValue m_Events; //Field offset: 0x20

	[Address(RVA = "0x19BF684", Offset = "0x19BF684", Length = "0x5C")]
	[Token(Token = "0x60002AE")]
	public SignalReceiver() { }

	[Address(RVA = "0x19BEE34", Offset = "0x19BEE34", Length = "0x6C")]
	[Token(Token = "0x60002A3")]
	public int AddEmptyReaction(UnityEvent reaction) { }

	[Address(RVA = "0x19BEC70", Offset = "0x19BEC70", Length = "0x138")]
	[Token(Token = "0x60002A2")]
	public void AddReaction(SignalAsset asset, UnityEvent reaction) { }

	[Address(RVA = "0x19BF42C", Offset = "0x19BF42C", Length = "0xC4")]
	[Token(Token = "0x60002AA")]
	public void ChangeReactionAtIndex(int idx, UnityEvent reaction) { }

	[Address(RVA = "0x19BF0B0", Offset = "0x19BF0B0", Length = "0x24C")]
	[Token(Token = "0x60002A8")]
	public void ChangeSignalAtIndex(int idx, SignalAsset newKey) { }

	[Address(RVA = "0x19BF060", Offset = "0x19BF060", Length = "0x50")]
	[Token(Token = "0x60002A7")]
	public int Count() { }

	[Address(RVA = "0x19BF034", Offset = "0x19BF034", Length = "0x2C")]
	[Token(Token = "0x60002A6")]
	public UnityEvent GetReaction(SignalAsset key) { }

	[Address(RVA = "0x19BF4F0", Offset = "0x19BF4F0", Length = "0xC8")]
	[Token(Token = "0x60002AB")]
	public UnityEvent GetReactionAtIndex(int idx) { }

	[Address(RVA = "0x19BF01C", Offset = "0x19BF01C", Length = "0x18")]
	[Token(Token = "0x60002A5")]
	public IEnumerable<SignalAsset> GetRegisteredSignals() { }

	[Address(RVA = "0x19BF5B8", Offset = "0x19BF5B8", Length = "0xC8")]
	[Token(Token = "0x60002AC")]
	public SignalAsset GetSignalAssetAtIndex(int idx) { }

	[Address(RVA = "0x19BF680", Offset = "0x19BF680", Length = "0x4")]
	[Token(Token = "0x60002AD")]
	private void OnEnable() { }

	[Address(RVA = "0x19BEA94", Offset = "0x19BEA94", Length = "0x124")]
	[Token(Token = "0x60002A1")]
	public override void OnNotify(Playable origin, INotification notification, object context) { }

	[Address(RVA = "0x19BEEA0", Offset = "0x19BEEA0", Length = "0xBC")]
	[Token(Token = "0x60002A4")]
	public void Remove(SignalAsset asset) { }

	[Address(RVA = "0x19BF2FC", Offset = "0x19BF2FC", Length = "0x9C")]
	[Token(Token = "0x60002A9")]
	public void RemoveAtIndex(int idx) { }

}

