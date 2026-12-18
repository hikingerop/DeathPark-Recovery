namespace UnityEngine.Rendering;

[Token(Token = "0x20001E8")]
public class VolumeComponent : ScriptableObject
{
	[CompilerGenerated]
	[Token(Token = "0x20001EA")]
	private sealed class <>c
	{
		[Token(Token = "0x4000947")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000948")]
		public static Func<FieldInfo, Int32> <>9__10_0; //Field offset: 0x8

		[Address(RVA = "0x1959798", Offset = "0x1959798", Length = "0x5C")]
		[Token(Token = "0x6000E06")]
		private static <>c() { }

		[Address(RVA = "0x19597F4", Offset = "0x19597F4", Length = "0x8")]
		[Token(Token = "0x6000E07")]
		public <>c() { }

		[Address(RVA = "0x19597FC", Offset = "0x19597FC", Length = "0x24")]
		[Token(Token = "0x6000E08")]
		internal int <FindParameters>b__10_0(FieldInfo t) { }

	}

	[Token(Token = "0x20001E9")]
	internal sealed class Indent : PropertyAttribute
	{
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000946")]
		public readonly int relativeAmount; //Field offset: 0x14

		[Address(RVA = "0x1959770", Offset = "0x1959770", Length = "0x28")]
		[Token(Token = "0x6000E05")]
		public Indent(int relativeAmount = 1) { }

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000942")]
	public bool active; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000943")]
	private string <displayName>k__BackingField; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000944")]
	internal readonly List<VolumeParameter> parameterList; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000945")]
	private ReadOnlyCollection<VolumeParameter> m_ParameterReadOnlyCollection; //Field offset: 0x30

	[Token(Token = "0x170001CD")]
	public string displayName
	{
		[Address(RVA = "0x19583DC", Offset = "0x19583DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DF7")]
		 get { } //Length: 8
		[Address(RVA = "0x19583E4", Offset = "0x19583E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DF8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001CE")]
	public ReadOnlyCollection<VolumeParameter> parameters
	{
		[Address(RVA = "0x19583EC", Offset = "0x19583EC", Length = "0x60")]
		[Token(Token = "0x6000DF9")]
		 get { } //Length: 96
	}

	[Address(RVA = "0x19596D0", Offset = "0x19596D0", Length = "0xA0")]
	[Token(Token = "0x6000E04")]
	public VolumeComponent() { }

	[Address(RVA = "0x1959560", Offset = "0x1959560", Length = "0xAC")]
	[Token(Token = "0x6000E01")]
	public bool AnyPropertiesIsOverridden() { }

	[Address(RVA = "0x195844C", Offset = "0x195844C", Length = "0x5A8")]
	[Token(Token = "0x6000DFA")]
	internal static void FindParameters(object o, List<VolumeParameter> parameters, Func<FieldInfo, Boolean> filter = null) { }

	[Address(RVA = "0x19583DC", Offset = "0x19583DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DF7")]
	public string get_displayName() { }

	[Address(RVA = "0x19583EC", Offset = "0x19583EC", Length = "0x60")]
	[Token(Token = "0x6000DF9")]
	public ReadOnlyCollection<VolumeParameter> get_parameters() { }

	[Address(RVA = "0x19594A8", Offset = "0x19594A8", Length = "0xB8")]
	[Token(Token = "0x6000E00")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x195960C", Offset = "0x195960C", Length = "0x4")]
	[Token(Token = "0x6000E02")]
	protected override void OnDestroy() { }

	[Address(RVA = "0x1958CDC", Offset = "0x1958CDC", Length = "0x1AC")]
	[Token(Token = "0x6000DFC")]
	protected override void OnDisable() { }

	[Address(RVA = "0x19589F4", Offset = "0x19589F4", Length = "0x2E8")]
	[Token(Token = "0x6000DFB")]
	protected override void OnEnable() { }

	[Address(RVA = "0x1958E88", Offset = "0x1958E88", Length = "0x12C")]
	[Token(Token = "0x6000DFD")]
	public override void Override(VolumeComponent state, float interpFactor) { }

	[Address(RVA = "0x1959610", Offset = "0x1959610", Length = "0xC0")]
	[Token(Token = "0x6000E03")]
	public void Release() { }

	[Address(RVA = "0x19583E4", Offset = "0x19583E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DF8")]
	protected void set_displayName(string value) { }

	[Address(RVA = "0x1958FB4", Offset = "0x1958FB4", Length = "0x10")]
	[Token(Token = "0x6000DFE")]
	public void SetAllOverridesTo(bool state) { }

	[Address(RVA = "0x1958FC4", Offset = "0x1958FC4", Length = "0x3B8")]
	[Token(Token = "0x6000DFF")]
	internal void SetOverridesTo(IEnumerable<VolumeParameter> enumerable, bool state) { }

}

