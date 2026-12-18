namespace UnityEngine.Rendering;

[Token(Token = "0x2000219")]
public sealed class VolumeProfile : ScriptableObject
{
	[CompilerGenerated]
	[Token(Token = "0x200021B")]
	private sealed class <>c
	{
		[Token(Token = "0x4000976")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000977")]
		public static Predicate<VolumeComponent> <>9__6_0; //Field offset: 0x8

		[Address(RVA = "0x195C35C", Offset = "0x195C35C", Length = "0x5C")]
		[Token(Token = "0x6000EA2")]
		private static <>c() { }

		[Address(RVA = "0x195C3B8", Offset = "0x195C3B8", Length = "0x8")]
		[Token(Token = "0x6000EA3")]
		public <>c() { }

		[Address(RVA = "0x195C3C0", Offset = "0x195C3C0", Length = "0x5C")]
		[Token(Token = "0x6000EA4")]
		internal bool <OnEnable>b__6_0(VolumeComponent x) { }

	}

	[Flags]
	[Token(Token = "0x200021A")]
	public enum DirtyState
	{
		None = 0,
		DirtyByComponentChange = 1,
		DirtyByProfileReset = 2,
		Other = 4,
	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400096F")]
	public List<VolumeComponent> components; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000970")]
	internal DirtyState dirtyState; //Field offset: 0x20

	[Obsolete("This field was only public for editor access. #from(6000.0)")]
	[Token(Token = "0x170001E2")]
	public bool isDirty
	{
		[Address(RVA = "0x195B7D8", Offset = "0x195B7D8", Length = "0x10")]
		[Token(Token = "0x6000E8E")]
		 get { } //Length: 16
		[Address(RVA = "0x195B7E8", Offset = "0x195B7E8", Length = "0x20")]
		[Token(Token = "0x6000E8F")]
		 set { } //Length: 32
	}

	[Address(RVA = "0x195C2E0", Offset = "0x195C2E0", Length = "0x7C")]
	[Token(Token = "0x6000EA1")]
	public VolumeProfile() { }

	[Address(RVA = "0x195BA08", Offset = "0x195BA08", Length = "0x13C")]
	[Token(Token = "0x6000E94")]
	public VolumeComponent Add(Type type, bool overrides = false) { }

	[Address(RVA = "0xF5FBD0", Offset = "0xF5FBD0", Length = "0xC0")]
	[Token(Token = "0x6000E93")]
	public T Add(bool overrides = false) { }

	[Address(RVA = "0x195B7D8", Offset = "0x195B7D8", Length = "0x10")]
	[Token(Token = "0x6000E8E")]
	public bool get_isDirty() { }

	[Address(RVA = "0x195C120", Offset = "0x195C120", Length = "0xC4")]
	[Token(Token = "0x6000E9F")]
	internal int GetComponentListHashCode() { }

	[Address(RVA = "0x195C068", Offset = "0x195C068", Length = "0xB8")]
	[Token(Token = "0x6000E9E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x195BB44", Offset = "0x195BB44", Length = "0x210")]
	[Token(Token = "0x6000E98")]
	public bool Has(Type type) { }

	[Address(RVA = "0xF5FC90", Offset = "0xF5FC90", Length = "0x64")]
	[Token(Token = "0x6000E97")]
	public bool Has() { }

	[Address(RVA = "0x195BE68", Offset = "0x195BE68", Length = "0x200")]
	[Token(Token = "0x6000E99")]
	public bool HasSubclassOf(Type type) { }

	[Address(RVA = "0x195B904", Offset = "0x195B904", Length = "0xF4")]
	[Token(Token = "0x6000E91")]
	internal void OnDisable() { }

	[Address(RVA = "0x195B808", Offset = "0x195B808", Length = "0xFC")]
	[Token(Token = "0x6000E90")]
	private void OnEnable() { }

	[Address(RVA = "0xF5FCF4", Offset = "0xF5FCF4", Length = "0x64")]
	[Token(Token = "0x6000E95")]
	public void Remove() { }

	[Address(RVA = "0x195BD54", Offset = "0x195BD54", Length = "0x114")]
	[Token(Token = "0x6000E96")]
	public void Remove(Type type) { }

	[Address(RVA = "0x195B9F8", Offset = "0x195B9F8", Length = "0x10")]
	[Token(Token = "0x6000E92")]
	public void Reset() { }

	[Address(RVA = "0x195C1E4", Offset = "0x195C1E4", Length = "0xFC")]
	[Token(Token = "0x6000EA0")]
	internal void Sanitize() { }

	[Address(RVA = "0x195B7E8", Offset = "0x195B7E8", Length = "0x20")]
	[Token(Token = "0x6000E8F")]
	public void set_isDirty(bool value) { }

	[Address(RVA = "0xF5FD58", Offset = "0xF5FD58", Length = "0x78")]
	[Token(Token = "0x6000E9A")]
	public bool TryGet(out T component) { }

	[Address(RVA = "0xF5FDD0", Offset = "0xF5FDD0", Length = "0x2A8")]
	[Token(Token = "0x6000E9B")]
	public bool TryGet(Type type, out T component) { }

	[Address(RVA = "0xF60078", Offset = "0xF60078", Length = "0x280")]
	[Token(Token = "0x6000E9D")]
	public bool TryGetAllSubclassOf(Type type, List<T> result) { }

	[Address(RVA = "0xF602F8", Offset = "0xF602F8", Length = "0x290")]
	[Token(Token = "0x6000E9C")]
	public bool TryGetSubclassOf(Type type, out T component) { }

}

