namespace Tayx.Graphy;

[Token(Token = "0x2000004")]
public class GraphyDebugger : G_Singleton<GraphyDebugger>
{
	[CompilerGenerated]
	[Token(Token = "0x200000B")]
	private sealed class <>c
	{
		[Token(Token = "0x4000034")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000035")]
		public static Predicate<DebugPacket> <>9__24_0; //Field offset: 0x8

		[Address(RVA = "0x1795720", Offset = "0x1795720", Length = "0x5C")]
		[Token(Token = "0x6000019")]
		private static <>c() { }

		[Address(RVA = "0x179577C", Offset = "0x179577C", Length = "0x8")]
		[Token(Token = "0x600001A")]
		public <>c() { }

		[Address(RVA = "0x1795784", Offset = "0x1795784", Length = "0xC")]
		[Token(Token = "0x600001B")]
		internal bool <CheckDebugPackets>b__24_0(DebugPacket packet) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000C")]
	private sealed class <>c__DisplayClass18_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000036")]
		public int packetId; //Field offset: 0x10

		[Address(RVA = "0x1794A20", Offset = "0x1794A20", Length = "0x8")]
		[Token(Token = "0x600001C")]
		public <>c__DisplayClass18_0() { }

		[Address(RVA = "0x1795790", Offset = "0x1795790", Length = "0x20")]
		[Token(Token = "0x600001D")]
		internal bool <GetFirstDebugPacketWithId>b__0(DebugPacket x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000D")]
	private sealed class <>c__DisplayClass19_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000037")]
		public int packetId; //Field offset: 0x10

		[Address(RVA = "0x1794B00", Offset = "0x1794B00", Length = "0x8")]
		[Token(Token = "0x600001E")]
		public <>c__DisplayClass19_0() { }

		[Address(RVA = "0x17957B0", Offset = "0x17957B0", Length = "0x20")]
		[Token(Token = "0x600001F")]
		internal bool <GetAllDebugPacketsWithId>b__0(DebugPacket x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000E")]
	private sealed class <>c__DisplayClass21_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000038")]
		public int packetId; //Field offset: 0x10

		[Address(RVA = "0x1794C7C", Offset = "0x1794C7C", Length = "0x8")]
		[Token(Token = "0x6000020")]
		public <>c__DisplayClass21_0() { }

		[Address(RVA = "0x17957D0", Offset = "0x17957D0", Length = "0x20")]
		[Token(Token = "0x6000021")]
		internal bool <RemoveAllDebugPacketsWithId>b__0(DebugPacket x) { }

	}

	[Token(Token = "0x2000007")]
	internal enum ConditionEvaluation
	{
		All_conditions_must_be_met = 0,
		Only_one_condition_has_to_be_met = 1,
	}

	[Token(Token = "0x2000006")]
	internal enum DebugComparer
	{
		Less_than = 0,
		Equals_or_less_than = 1,
		Equals = 2,
		Equals_or_greater_than = 3,
		Greater_than = 4,
	}

	[Token(Token = "0x2000009")]
	internal struct DebugCondition
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000020")]
		[Tooltip("Variable to compare against")]
		public DebugVariable Variable; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000021")]
		[Tooltip("Comparer operator to use")]
		public DebugComparer Comparer; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000022")]
		[Tooltip("Value to compare against the chosen variable")]
		public float Value; //Field offset: 0x8

	}

	[Token(Token = "0x200000A")]
	internal class DebugPacket
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000023")]
		[Tooltip("If false, it won't be checked")]
		public bool Active; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000024")]
		[Tooltip("Optional Id. It's used to get or remove DebugPackets in runtime")]
		public int Id; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000025")]
		[Tooltip("If true, once the actions are executed, this DebugPacket will delete itself")]
		public bool ExecuteOnce; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000026")]
		[Tooltip("Time to wait before checking if conditions are met (use this to avoid low fps drops triggering the conditions when loading the game)")]
		public float InitSleepTime; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000027")]
		[Tooltip("Time to wait before checking if conditions are met again (once they have already been met and if ExecuteOnce is false)")]
		public float ExecuteSleepTime; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000028")]
		public ConditionEvaluation ConditionEvaluation; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000029")]
		[Tooltip("List of conditions that will be checked each frame")]
		public List<DebugCondition> DebugConditions; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400002A")]
		public MessageType MessageType; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Multiline]
		[Token(Token = "0x400002B")]
		public string Message; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400002C")]
		public bool TakeScreenshot; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400002D")]
		public string ScreenshotFileName; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400002E")]
		[Tooltip("If true, it pauses the editor")]
		public bool DebugBreak; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400002F")]
		public UnityEvent UnityEvents; //Field offset: 0x58
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000030")]
		public List<Action> Callbacks; //Field offset: 0x60
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000031")]
		private bool canBeChecked; //Field offset: 0x68
		[FieldOffset(Offset = "0x69")]
		[Token(Token = "0x4000032")]
		private bool executed; //Field offset: 0x69
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000033")]
		private float timePassed; //Field offset: 0x6C

		[Token(Token = "0x17000001")]
		public bool Check
		{
			[Address(RVA = "0x1795718", Offset = "0x1795718", Length = "0x8")]
			[Token(Token = "0x6000015")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x17945C0", Offset = "0x17945C0", Length = "0x10C")]
		[Token(Token = "0x6000018")]
		public DebugPacket() { }

		[Address(RVA = "0x179570C", Offset = "0x179570C", Length = "0xC")]
		[Token(Token = "0x6000017")]
		public void Executed() { }

		[Address(RVA = "0x1795718", Offset = "0x1795718", Length = "0x8")]
		[Token(Token = "0x6000015")]
		public bool get_Check() { }

		[Address(RVA = "0x1794F2C", Offset = "0x1794F2C", Length = "0x60")]
		[Token(Token = "0x6000016")]
		public void Update() { }

	}

	[Token(Token = "0x2000005")]
	internal enum DebugVariable
	{
		Fps = 0,
		Fps_Min = 1,
		Fps_Max = 2,
		Fps_Avg = 3,
		Ram_Allocated = 4,
		Ram_Reserved = 5,
		Ram_Mono = 6,
		Audio_DB = 7,
	}

	[Token(Token = "0x2000008")]
	internal enum MessageType
	{
		Log = 0,
		Warning = 1,
		Error = 2,
	}

	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000006")]
	private List<DebugPacket> m_debugPackets; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000007")]
	private G_FpsMonitor m_fpsMonitor; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000008")]
	private G_RamMonitor m_ramMonitor; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000009")]
	private G_AudioMonitor m_audioMonitor; //Field offset: 0x38

	[Address(RVA = "0x1793DC8", Offset = "0x1793DC8", Length = "0xB4")]
	[Token(Token = "0x6000003")]
	protected GraphyDebugger() { }

	[Address(RVA = "0x1794D18", Offset = "0x1794D18", Length = "0x214")]
	[Token(Token = "0x6000010")]
	public void AddCallbackToAllDebugPacketWithId(Action callback, int id) { }

	[Address(RVA = "0x1794C84", Offset = "0x1794C84", Length = "0x94")]
	[Token(Token = "0x600000F")]
	public void AddCallbackToFirstDebugPacketWithId(Action callback, int id) { }

	[Address(RVA = "0x179444C", Offset = "0x179444C", Length = "0x60")]
	[Token(Token = "0x6000006")]
	public void AddNewDebugPacket(DebugPacket newDebugPacket) { }

	[Address(RVA = "0x17944AC", Offset = "0x17944AC", Length = "0x114")]
	[Token(Token = "0x6000007")]
	public void AddNewDebugPacket(int newId, DebugCondition newDebugCondition, MessageType newMessageType, string newMessage, bool newDebugBreak, Action newCallback) { }

	[Address(RVA = "0x17946CC", Offset = "0x17946CC", Length = "0xD0")]
	[Token(Token = "0x6000008")]
	public void AddNewDebugPacket(int newId, List<DebugCondition> newDebugConditions, MessageType newMessageType, string newMessage, bool newDebugBreak, Action newCallback) { }

	[Address(RVA = "0x179479C", Offset = "0x179479C", Length = "0xF0")]
	[Token(Token = "0x6000009")]
	public void AddNewDebugPacket(int newId, DebugCondition newDebugCondition, MessageType newMessageType, string newMessage, bool newDebugBreak, List<Action> newCallbacks) { }

	[Address(RVA = "0x179488C", Offset = "0x179488C", Length = "0xAC")]
	[Token(Token = "0x600000A")]
	public void AddNewDebugPacket(int newId, List<DebugCondition> newDebugConditions, MessageType newMessageType, string newMessage, bool newDebugBreak, List<Action> newCallbacks) { }

	[Address(RVA = "0x1793F40", Offset = "0x1793F40", Length = "0x50C")]
	[Token(Token = "0x6000011")]
	private void CheckDebugPackets() { }

	[Address(RVA = "0x1794F8C", Offset = "0x1794F8C", Length = "0x114")]
	[Token(Token = "0x6000012")]
	private bool CheckIfConditionIsMet(DebugCondition debugCondition) { }

	[Address(RVA = "0x17950A0", Offset = "0x17950A0", Length = "0x448")]
	[Token(Token = "0x6000014")]
	private void ExecuteOperationsInDebugPacket(DebugPacket debugPacket) { }

	[Address(RVA = "0x1794A28", Offset = "0x1794A28", Length = "0xD8")]
	[Token(Token = "0x600000C")]
	public List<DebugPacket> GetAllDebugPacketsWithId(int packetId) { }

	[Address(RVA = "0x1794938", Offset = "0x1794938", Length = "0xE8")]
	[Token(Token = "0x600000B")]
	public DebugPacket GetFirstDebugPacketWithId(int packetId) { }

	[Address(RVA = "0x17954E8", Offset = "0x17954E8", Length = "0x224")]
	[Token(Token = "0x6000013")]
	private float GetRequestedValueFromDebugVariable(DebugVariable debugVariable) { }

	[Address(RVA = "0x1794B94", Offset = "0x1794B94", Length = "0xE8")]
	[Token(Token = "0x600000E")]
	public void RemoveAllDebugPacketsWithId(int packetId) { }

	[Address(RVA = "0x1794B08", Offset = "0x1794B08", Length = "0x8C")]
	[Token(Token = "0x600000D")]
	public void RemoveFirstDebugPacketWithId(int packetId) { }

	[Address(RVA = "0x1793E7C", Offset = "0x1793E7C", Length = "0xC0")]
	[Token(Token = "0x6000004")]
	private void Start() { }

	[Address(RVA = "0x1793F3C", Offset = "0x1793F3C", Length = "0x4")]
	[Token(Token = "0x6000005")]
	private void Update() { }

}

