namespace Newtonsoft.Json.Linq;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000E1")]
public class JObject : JContainer, IDictionary<String, JToken>, ICollection<KeyValuePair`2<String, JToken>>, IEnumerable<KeyValuePair`2<String, JToken>>, IEnumerable, INotifyPropertyChanged, ICustomTypeDescriptor
{
	[CompilerGenerated]
	[Token(Token = "0x20000E4")]
	private sealed class <GetEnumerator>d__64 : IEnumerator<KeyValuePair`2<String, JToken>>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000342")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		[Token(Token = "0x4000343")]
		private KeyValuePair<String, JToken> <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x28")]
		[Nullable(0)]
		[Token(Token = "0x4000344")]
		public JObject <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		[Token(Token = "0x4000345")]
		private IEnumerator<JToken> <>7__wrap1; //Field offset: 0x30

		[Token(Token = "0x1700012A")]
		private override KeyValuePair<String, JToken> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Current
		{
			[Address(RVA = "0x137A1A4", Offset = "0x137A1A4", Length = "0xC")]
			[DebuggerHidden]
			[Token(Token = "0x60006CF")]
			private get { } //Length: 12
		}

		[Token(Token = "0x1700012B")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x137A1E8", Offset = "0x137A1E8", Length = "0x5C")]
			[DebuggerHidden]
			[Token(Token = "0x60006D1")]
			private get { } //Length: 92
		}

		[Address(RVA = "0x13793B4", Offset = "0x13793B4", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60006CB")]
		public <GetEnumerator>d__64(int <>1__state) { }

		[Address(RVA = "0x137A0F4", Offset = "0x137A0F4", Length = "0xB0")]
		[Token(Token = "0x60006CE")]
		private void <>m__Finally1() { }

		[Address(RVA = "0x1379E24", Offset = "0x1379E24", Length = "0x2D0")]
		[Token(Token = "0x60006CD")]
		private override bool MoveNext() { }

		[Address(RVA = "0x137A1A4", Offset = "0x137A1A4", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x60006CF")]
		private override KeyValuePair<String, JToken> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.get_Current() { }

		[Address(RVA = "0x137A1E8", Offset = "0x137A1E8", Length = "0x5C")]
		[DebuggerHidden]
		[Token(Token = "0x60006D1")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x137A1B0", Offset = "0x137A1B0", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60006D0")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1379E08", Offset = "0x1379E08", Length = "0x1C")]
		[DebuggerHidden]
		[Token(Token = "0x60006CC")]
		private override void System.IDisposable.Dispose() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	[Token(Token = "0x20000E2")]
	private class JObjectDynamicProxy : DynamicProxy<JObject>
	{
		[CompilerGenerated]
		[Token(Token = "0x20000E3")]
		private sealed class <>c
		{
			[Nullable(0)]
			[Token(Token = "0x4000340")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(0)]
			[Token(Token = "0x4000341")]
			public static Func<JProperty, String> <>9__2_0; //Field offset: 0x8

			[Address(RVA = "0x1379D90", Offset = "0x1379D90", Length = "0x5C")]
			[Token(Token = "0x60006C8")]
			private static <>c() { }

			[Address(RVA = "0x1379DEC", Offset = "0x1379DEC", Length = "0x8")]
			[Token(Token = "0x60006C9")]
			public <>c() { }

			[Address(RVA = "0x1379DF4", Offset = "0x1379DF4", Length = "0x14")]
			[NullableContext(0)]
			[Token(Token = "0x60006CA")]
			internal string <GetDynamicMemberNames>b__2_0(JProperty p) { }

		}


		[Address(RVA = "0x1379B24", Offset = "0x1379B24", Length = "0x48")]
		[Token(Token = "0x60006C7")]
		public JObjectDynamicProxy() { }

		[Address(RVA = "0x1379C84", Offset = "0x1379C84", Length = "0x10C")]
		[Token(Token = "0x60006C6")]
		public virtual IEnumerable<String> GetDynamicMemberNames(JObject instance) { }

		[Address(RVA = "0x1379B6C", Offset = "0x1379B6C", Length = "0x38")]
		[Token(Token = "0x60006C4")]
		public virtual bool TryGetMember(JObject instance, GetMemberBinder binder, out object result) { }

		[Address(RVA = "0x1379BA4", Offset = "0x1379BA4", Length = "0xE0")]
		[Token(Token = "0x60006C5")]
		public virtual bool TrySetMember(JObject instance, SetMemberBinder binder, object value) { }

	}

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400033D")]
	private readonly JPropertyKeyedCollection _properties; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0x58")]
	[Nullable(2)]
	[Token(Token = "0x400033E")]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x58
	[CompilerGenerated]
	[FieldOffset(Offset = "0x60")]
	[Nullable(2)]
	[Token(Token = "0x400033F")]
	private PropertyChangingEventHandler PropertyChanging; //Field offset: 0x60

	[Nullable(2)]
	[Token(Token = "0x14000004")]
	public override event PropertyChangedEventHandler PropertyChanged
	{
		[Address(RVA = "0x1377908", Offset = "0x1377908", Length = "0x9C")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x600069B")]
		 add { } //Length: 156
		[Address(RVA = "0x13779A4", Offset = "0x13779A4", Length = "0x9C")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x600069C")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x17000124")]
	protected virtual IList<JToken> ChildrenTokens
	{
		[Address(RVA = "0x1377900", Offset = "0x1377900", Length = "0x8")]
		[Token(Token = "0x600069A")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x17000126")]
	public override JToken Item
	{
		[Address(RVA = "0x1378210", Offset = "0x1378210", Length = "0x80")]
		[Token(Token = "0x60006AB")]
		 get { } //Length: 128
		[Address(RVA = "0x1378290", Offset = "0x1378290", Length = "0x78")]
		[Token(Token = "0x60006AC")]
		 set { } //Length: 120
	}

	[Token(Token = "0x17000129")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.IsReadOnly
	{
		[Address(RVA = "0x1379184", Offset = "0x1379184", Length = "0x8")]
		[Token(Token = "0x60006B9")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000127")]
	private override ICollection<String> System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.Keys
	{
		[Address(RVA = "0x13788C0", Offset = "0x13788C0", Length = "0x14")]
		[Token(Token = "0x60006B1")]
		private get { } //Length: 20
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	[Token(Token = "0x17000128")]
	private override ICollection<JToken> System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.Values
	{
		[Address(RVA = "0x1378A00", Offset = "0x1378A00", Length = "0x38")]
		[Token(Token = "0x60006B4")]
		private get { } //Length: 56
	}

	[Token(Token = "0x17000125")]
	public virtual JTokenType Type
	{
		[Address(RVA = "0x13781C0", Offset = "0x13781C0", Length = "0x8")]
		[Token(Token = "0x60006A8")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1376FE8", Offset = "0x1376FE8", Length = "0x58")]
	[Token(Token = "0x600069D")]
	public JObject() { }

	[Address(RVA = "0x1377AD0", Offset = "0x1377AD0", Length = "0x6C")]
	[Token(Token = "0x600069E")]
	public JObject(JObject other) { }

	[Address(RVA = "0x1377B3C", Offset = "0x1377B3C", Length = "0x70")]
	[Token(Token = "0x600069F")]
	internal JObject(JObject other, JsonCloneSettings settings) { }

	[Address(RVA = "0x1377BAC", Offset = "0x1377BAC", Length = "0x4")]
	[Token(Token = "0x60006A0")]
	public JObject(Object[] content) { }

	[Address(RVA = "0x1377BB0", Offset = "0x1377BB0", Length = "0x7C")]
	[Token(Token = "0x60006A1")]
	public JObject(object content) { }

	[Address(RVA = "0x1378388", Offset = "0x1378388", Length = "0x7C")]
	[Token(Token = "0x60006AF")]
	public override void Add(string propertyName, JToken value) { }

	[Address(RVA = "0x1377908", Offset = "0x1377908", Length = "0x9C")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x600069B")]
	public override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	[Address(RVA = "0x1378158", Offset = "0x1378158", Length = "0x68")]
	[Token(Token = "0x60006A7")]
	internal virtual JToken CloneToken(JsonCloneSettings settings) { }

	[Address(RVA = "0x13787A8", Offset = "0x13787A8", Length = "0x6C")]
	[Token(Token = "0x60006B0")]
	public override bool ContainsKey(string propertyName) { }

	[Address(RVA = "0x1377900", Offset = "0x1377900", Length = "0x8")]
	[Token(Token = "0x600069A")]
	protected virtual IList<JToken> get_ChildrenTokens() { }

	[Address(RVA = "0x1378210", Offset = "0x1378210", Length = "0x80")]
	[Token(Token = "0x60006AB")]
	public override JToken get_Item(string propertyName) { }

	[Address(RVA = "0x13781C0", Offset = "0x13781C0", Length = "0x8")]
	[Token(Token = "0x60006A8")]
	public virtual JTokenType get_Type() { }

	[Address(RVA = "0x1379354", Offset = "0x1379354", Length = "0x60")]
	[IteratorStateMachine(typeof(<GetEnumerator>d__64))]
	[Token(Token = "0x60006BB")]
	public override IEnumerator<KeyValuePair`2<String, JToken>> GetEnumerator() { }

	[Address(RVA = "0x1379A74", Offset = "0x1379A74", Length = "0xB0")]
	[Token(Token = "0x60006C3")]
	protected virtual DynamicMetaObject GetMetaObject(Expression parameter) { }

	[Address(RVA = "0x1377C2C", Offset = "0x1377C2C", Length = "0x20")]
	[NullableContext(2)]
	[Token(Token = "0x60006A2")]
	internal virtual int IndexOfItem(JToken item) { }

	[Address(RVA = "0x1377CF0", Offset = "0x1377CF0", Length = "0x70")]
	[NullableContext(2)]
	[Token(Token = "0x60006A3")]
	internal virtual bool InsertItem(int index, JToken item, bool skipParentCheck, bool copyAnnotations) { }

	[Address(RVA = "0x1377FEC", Offset = "0x1377FEC", Length = "0x14C")]
	[Token(Token = "0x60006A5")]
	internal void InternalPropertyChanged(JProperty childProperty) { }

	[Address(RVA = "0x1378138", Offset = "0x1378138", Length = "0x20")]
	[Token(Token = "0x60006A6")]
	internal void InternalPropertyChanging(JProperty childProperty) { }

	[Address(RVA = "0x1378404", Offset = "0x1378404", Length = "0x1C4")]
	[Token(Token = "0x60006AD")]
	public static JObject Load(JsonReader reader, JsonLoadSettings settings) { }

	[Address(RVA = "0x13793DC", Offset = "0x13793DC", Length = "0x90")]
	[Token(Token = "0x60006BC")]
	protected override void OnPropertyChanged(string propertyName) { }

	[Address(RVA = "0x137946C", Offset = "0x137946C", Length = "0x90")]
	[Token(Token = "0x60006BD")]
	protected override void OnPropertyChanging(string propertyName) { }

	[Address(RVA = "0x13781C8", Offset = "0x13781C8", Length = "0x48")]
	[Token(Token = "0x60006A9")]
	public IEnumerable<JProperty> Properties() { }

	[Address(RVA = "0x13772C8", Offset = "0x13772C8", Length = "0x194")]
	[Token(Token = "0x60006AA")]
	public JProperty Property(string name, StringComparison comparison) { }

	[Address(RVA = "0x137892C", Offset = "0x137892C", Length = "0x2C")]
	[Token(Token = "0x60006B2")]
	public override bool Remove(string propertyName) { }

	[Address(RVA = "0x13779A4", Offset = "0x13779A4", Length = "0x9C")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x600069C")]
	public override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	[Address(RVA = "0x1378290", Offset = "0x1378290", Length = "0x78")]
	[Token(Token = "0x60006AC")]
	public override void set_Item(string propertyName, JToken value) { }

	[Address(RVA = "0x1378A38", Offset = "0x1378A38", Length = "0x198")]
	[Token(Token = "0x60006B5")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Add(KeyValuePair<String, JToken> item) { }

	[Address(RVA = "0x1378BD0", Offset = "0x1378BD0", Length = "0x10")]
	[Token(Token = "0x60006B6")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Clear() { }

	[Address(RVA = "0x1378BE0", Offset = "0x1378BE0", Length = "0x174")]
	[Token(Token = "0x60006B7")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Contains(KeyValuePair<String, JToken> item) { }

	[Address(RVA = "0x1378D54", Offset = "0x1378D54", Length = "0x430")]
	[Token(Token = "0x60006B8")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.CopyTo(KeyValuePair<String, JToken>[] array, int arrayIndex) { }

	[Address(RVA = "0x1379184", Offset = "0x1379184", Length = "0x8")]
	[Token(Token = "0x60006B9")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.get_IsReadOnly() { }

	[Address(RVA = "0x137918C", Offset = "0x137918C", Length = "0x1C8")]
	[Token(Token = "0x60006BA")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Remove(KeyValuePair<String, JToken> item) { }

	[Address(RVA = "0x13788C0", Offset = "0x13788C0", Length = "0x14")]
	[Token(Token = "0x60006B1")]
	private override ICollection<String> System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.get_Keys() { }

	[Address(RVA = "0x1378A00", Offset = "0x1378A00", Length = "0x38")]
	[Token(Token = "0x60006B4")]
	private override ICollection<JToken> System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.get_Values() { }

	[Address(RVA = "0x137994C", Offset = "0x137994C", Length = "0x58")]
	[Token(Token = "0x60006C0")]
	private override AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

	[Address(RVA = "0x13799A4", Offset = "0x13799A4", Length = "0x54")]
	[Token(Token = "0x60006C1")]
	private override TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

	[Address(RVA = "0x13794FC", Offset = "0x13794FC", Length = "0x9C")]
	[Token(Token = "0x60006BE")]
	private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

	[Address(RVA = "0x1379598", Offset = "0x1379598", Length = "0x3A8")]
	[Token(Token = "0x60006BF")]
	private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

	[Address(RVA = "0x13799F8", Offset = "0x13799F8", Length = "0x7C")]
	[NullableContext(2)]
	[Token(Token = "0x60006C2")]
	private override object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

	[Address(RVA = "0x13789C0", Offset = "0x13789C0", Length = "0x40")]
	[Token(Token = "0x60006B3")]
	public override bool TryGetValue(string propertyName, out JToken value) { }

	[Address(RVA = "0x1377D60", Offset = "0x1377D60", Length = "0x214")]
	[Token(Token = "0x60006A4")]
	internal virtual void ValidateToken(JToken o, JToken existing) { }

	[Address(RVA = "0x13785C8", Offset = "0x13785C8", Length = "0xF4")]
	[Token(Token = "0x60006AE")]
	public virtual void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

}

