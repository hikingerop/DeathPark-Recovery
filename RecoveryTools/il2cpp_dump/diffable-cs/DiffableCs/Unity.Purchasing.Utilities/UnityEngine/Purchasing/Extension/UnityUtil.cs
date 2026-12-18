namespace UnityEngine.Purchasing.Extension;

[Token(Token = "0x200001A")]
internal class UnityUtil : IUtil
{
	[Token(Token = "0x4000031")]
	private static readonly List<RuntimePlatform> s_PcControlledPlatforms; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002F")]
	private IThreadUtils m_ThreadUtils; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000030")]
	private IMonoBehaviourUtil m_MonoBehaviourUtils; //Field offset: 0x18

	[Address(RVA = "0x18D5138", Offset = "0x18D5138", Length = "0x11C")]
	[Token(Token = "0x6000057")]
	private static UnityUtil() { }

	[Address(RVA = "0x18D4FD0", Offset = "0x18D4FD0", Length = "0x2C")]
	[Preserve]
	[Token(Token = "0x6000054")]
	public UnityUtil(IThreadUtils threadUtils, IMonoBehaviourUtil monoBehaviorUtil) { }

	[Address(RVA = "0x18D4FFC", Offset = "0x18D4FFC", Length = "0x4")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	[Token(Token = "0x6000055")]
	private static void ResetStaticsOnLoad() { }

	[Address(RVA = "0x18D5000", Offset = "0x18D5000", Length = "0x138")]
	[Token(Token = "0x6000056")]
	public override void RunOnMainThread(Action runnable) { }

}

