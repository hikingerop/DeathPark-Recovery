namespace UnityEngine.Rendering.PostProcessing;

[Token(Token = "0x2000071")]
public sealed class PostProcessProfile : ScriptableObject
{
	[CompilerGenerated]
	[Token(Token = "0x2000072")]
	private sealed class <>c
	{
		[Token(Token = "0x40001D8")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40001D9")]
		public static Predicate<PostProcessEffectSettings> <>9__2_0; //Field offset: 0x8

		[Address(RVA = "0x17CDFB8", Offset = "0x17CDFB8", Length = "0x5C")]
		[Token(Token = "0x600017D")]
		private static <>c() { }

		[Address(RVA = "0x17CE014", Offset = "0x17CE014", Length = "0x8")]
		[Token(Token = "0x600017E")]
		public <>c() { }

		[Address(RVA = "0x17CE01C", Offset = "0x17CE01C", Length = "0x5C")]
		[Token(Token = "0x600017F")]
		internal bool <OnEnable>b__2_0(PostProcessEffectSettings x) { }

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001D6")]
	[Tooltip("A list of all settings currently stored in this profile.")]
	public List<PostProcessEffectSettings> settings; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001D7")]
	public bool isDirty; //Field offset: 0x20

	[Address(RVA = "0x17CDF34", Offset = "0x17CDF34", Length = "0x84")]
	[Token(Token = "0x600017C")]
	public PostProcessProfile() { }

	[Address(RVA = "0xF47794", Offset = "0xF47794", Length = "0xB0")]
	[Token(Token = "0x6000173")]
	public T AddSettings() { }

	[Address(RVA = "0x17CDA68", Offset = "0x17CDA68", Length = "0x15C")]
	[Token(Token = "0x6000174")]
	public PostProcessEffectSettings AddSettings(Type type) { }

	[Address(RVA = "0x17CC980", Offset = "0x17CC980", Length = "0xD0")]
	[Token(Token = "0x6000175")]
	public PostProcessEffectSettings AddSettings(PostProcessEffectSettings effect) { }

	[Address(RVA = "0xF47844", Offset = "0xF47844", Length = "0x224")]
	[Token(Token = "0x600017A")]
	public T GetSetting() { }

	[Address(RVA = "0xF47A68", Offset = "0xF47A68", Length = "0x64")]
	[Token(Token = "0x6000178")]
	public bool HasSettings() { }

	[Address(RVA = "0x17CDBC4", Offset = "0x17CDBC4", Length = "0x210")]
	[Token(Token = "0x6000179")]
	public bool HasSettings(Type type) { }

	[Address(RVA = "0x17CD96C", Offset = "0x17CD96C", Length = "0xFC")]
	[Token(Token = "0x6000172")]
	private void OnEnable() { }

	[Address(RVA = "0xF47ACC", Offset = "0xF47ACC", Length = "0x64")]
	[Token(Token = "0x6000176")]
	public void RemoveSettings() { }

	[Address(RVA = "0x17CDDD4", Offset = "0x17CDDD4", Length = "0x160")]
	[Token(Token = "0x6000177")]
	public void RemoveSettings(Type type) { }

	[Address(RVA = "0xF47B30", Offset = "0xF47B30", Length = "0x2D0")]
	[Token(Token = "0x600017B")]
	public bool TryGetSettings(out T outSetting) { }

}

