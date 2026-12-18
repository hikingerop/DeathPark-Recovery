//Type is in global namespace

[Token(Token = "0x20001E7")]
public class TargetManager : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20001E8")]
	private sealed class <>c
	{
		[Token(Token = "0x40007B0")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40007B1")]
		public static Func<KeyValuePair`2<String, Boolean>, Boolean> <>9__9_0; //Field offset: 0x8
		[Token(Token = "0x40007B2")]
		public static Func<KeyValuePair`2<String, Boolean>, Boolean> <>9__10_0; //Field offset: 0x10
		[Token(Token = "0x40007B3")]
		public static Func<KeyValuePair`2<String, Boolean>, Boolean> <>9__12_0; //Field offset: 0x18

		[Address(RVA = "0xE72730", Offset = "0xE72730", Length = "0x5C")]
		[Token(Token = "0x60009FF")]
		private static <>c() { }

		[Address(RVA = "0xE7278C", Offset = "0xE7278C", Length = "0x8")]
		[Token(Token = "0x6000A00")]
		public <>c() { }

		[Address(RVA = "0xE7285C", Offset = "0xE7285C", Length = "0xC8")]
		[Token(Token = "0x6000A02")]
		internal bool <GetCoinsForTarget>b__10_0(KeyValuePair<String, Boolean> x) { }

		[Address(RVA = "0xE72794", Offset = "0xE72794", Length = "0xC8")]
		[Token(Token = "0x6000A01")]
		internal bool <GetNextTarget>b__9_0(KeyValuePair<String, Boolean> x) { }

		[Address(RVA = "0xE72924", Offset = "0xE72924", Length = "0xC8")]
		[Token(Token = "0x6000A03")]
		internal bool <ShowNextTarget>b__12_0(KeyValuePair<String, Boolean> x) { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007AD")]
	private Dictionary<String, Boolean> _targets; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40007AE")]
	private readonly Dictionary<String, Int32> _targetIds; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40007AF")]
	private bool <IsFirstTarget>k__BackingField; //Field offset: 0x30

	[Token(Token = "0x1700019C")]
	public bool IsFirstTarget
	{
		[Address(RVA = "0xE71300", Offset = "0xE71300", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009F5")]
		 get { } //Length: 8
		[Address(RVA = "0xE71308", Offset = "0xE71308", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60009F6")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700019B")]
	public Dictionary<String, Boolean> Targets
	{
		[Address(RVA = "0xE712F8", Offset = "0xE712F8", Length = "0x8")]
		[Token(Token = "0x60009F4")]
		 get { } //Length: 8
	}

	[Address(RVA = "0xE72350", Offset = "0xE72350", Length = "0x3E0")]
	[Token(Token = "0x60009FE")]
	public TargetManager() { }

	[Address(RVA = "0xE7199C", Offset = "0xE7199C", Length = "0x468")]
	[Token(Token = "0x60009FA")]
	public void Done(string doneTargetId) { }

	[Address(RVA = "0xE71300", Offset = "0xE71300", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009F5")]
	public bool get_IsFirstTarget() { }

	[Address(RVA = "0xE712F8", Offset = "0xE712F8", Length = "0x8")]
	[Token(Token = "0x60009F4")]
	public Dictionary<String, Boolean> get_Targets() { }

	[Address(RVA = "0xE7179C", Offset = "0xE7179C", Length = "0x200")]
	[Token(Token = "0x60009F9")]
	public int GetCoinsForTarget() { }

	[Address(RVA = "0xE715D8", Offset = "0xE715D8", Length = "0x1C4")]
	[Token(Token = "0x60009F8")]
	public string GetNextTarget() { }

	[Address(RVA = "0xE71310", Offset = "0xE71310", Length = "0x2C8")]
	[Token(Token = "0x60009F7")]
	public void Init() { }

	[Address(RVA = "0xE6DD1C", Offset = "0xE6DD1C", Length = "0x1E4")]
	[Token(Token = "0x60009FD")]
	public void LoadProgress(List<String> completedTargets) { }

	[Address(RVA = "0xE71308", Offset = "0xE71308", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60009F6")]
	public void set_IsFirstTarget(bool value) { }

	[Address(RVA = "0xE71E04", Offset = "0xE71E04", Length = "0x274")]
	[Token(Token = "0x60009FB")]
	public void ShowNextTarget() { }

	[Address(RVA = "0xE72078", Offset = "0xE72078", Length = "0x2D8")]
	[Token(Token = "0x60009FC")]
	public void Test(string endTargetId) { }

}

