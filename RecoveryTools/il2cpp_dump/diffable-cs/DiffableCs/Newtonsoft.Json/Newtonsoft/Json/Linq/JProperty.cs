namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000E5")]
public class JProperty : JContainer
{
	[DefaultMember("Item")]
	[Nullable(0)]
	[Token(Token = "0x20000E6")]
	private class JPropertyList : IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable
	{
		[CompilerGenerated]
		[Token(Token = "0x20000E7")]
		private sealed class <GetEnumerator>d__1 : IEnumerator<JToken>, IEnumerator, IDisposable
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000349")]
			private int <>1__state; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400034A")]
			private JToken <>2__current; //Field offset: 0x18
			[FieldOffset(Offset = "0x20")]
			[Nullable(0)]
			[Token(Token = "0x400034B")]
			public JPropertyList <>4__this; //Field offset: 0x20

			[Token(Token = "0x17000133")]
			private override JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.Current
			{
				[Address(RVA = "0x137AD1C", Offset = "0x137AD1C", Length = "0x8")]
				[DebuggerHidden]
				[Token(Token = "0x60006F7")]
				private get { } //Length: 8
			}

			[Token(Token = "0x17000134")]
			private override object System.Collections.IEnumerator.Current
			{
				[Address(RVA = "0x137AD5C", Offset = "0x137AD5C", Length = "0x8")]
				[DebuggerHidden]
				[Token(Token = "0x60006F9")]
				private get { } //Length: 8
			}

			[Address(RVA = "0x137AB38", Offset = "0x137AB38", Length = "0x28")]
			[DebuggerHidden]
			[Token(Token = "0x60006F4")]
			public <GetEnumerator>d__1(int <>1__state) { }

			[Address(RVA = "0x137ACC8", Offset = "0x137ACC8", Length = "0x54")]
			[Token(Token = "0x60006F6")]
			private override bool MoveNext() { }

			[Address(RVA = "0x137AD1C", Offset = "0x137AD1C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60006F7")]
			private override JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.get_Current() { }

			[Address(RVA = "0x137AD5C", Offset = "0x137AD5C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60006F9")]
			private override object System.Collections.IEnumerator.get_Current() { }

			[Address(RVA = "0x137AD24", Offset = "0x137AD24", Length = "0x38")]
			[DebuggerHidden]
			[Token(Token = "0x60006F8")]
			private override void System.Collections.IEnumerator.Reset() { }

			[Address(RVA = "0x137ACC4", Offset = "0x137ACC4", Length = "0x4")]
			[DebuggerHidden]
			[Token(Token = "0x60006F5")]
			private override void System.IDisposable.Dispose() { }

		}

		[FieldOffset(Offset = "0x10")]
		[Nullable(2)]
		[Token(Token = "0x4000348")]
		internal JToken _token; //Field offset: 0x10

		[Token(Token = "0x17000130")]
		public override int Count
		{
			[Address(RVA = "0x137AC04", Offset = "0x137AC04", Length = "0x10")]
			[Token(Token = "0x60006EC")]
			 get { } //Length: 16
		}

		[Token(Token = "0x17000131")]
		public override bool IsReadOnly
		{
			[Address(RVA = "0x137AC14", Offset = "0x137AC14", Length = "0x8")]
			[Token(Token = "0x60006ED")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000132")]
		public override JToken Item
		{
			[Address(RVA = "0x137AC3C", Offset = "0x137AC3C", Length = "0x44")]
			[Token(Token = "0x60006F1")]
			 get { } //Length: 68
			[Address(RVA = "0x137AC80", Offset = "0x137AC80", Length = "0x44")]
			[Token(Token = "0x60006F2")]
			 set { } //Length: 68
		}

		[Address(RVA = "0x137A2DC", Offset = "0x137A2DC", Length = "0x8")]
		[Token(Token = "0x60006F3")]
		public JPropertyList() { }

		[Address(RVA = "0x137AB64", Offset = "0x137AB64", Length = "0x8")]
		[Token(Token = "0x60006E7")]
		public override void Add(JToken item) { }

		[Address(RVA = "0x137AB6C", Offset = "0x137AB6C", Length = "0x8")]
		[Token(Token = "0x60006E8")]
		public override void Clear() { }

		[Address(RVA = "0x137AB74", Offset = "0x137AB74", Length = "0x10")]
		[Token(Token = "0x60006E9")]
		public override bool Contains(JToken item) { }

		[Address(RVA = "0x137AB84", Offset = "0x137AB84", Length = "0x64")]
		[Token(Token = "0x60006EA")]
		public override void CopyTo(JToken[] array, int arrayIndex) { }

		[Address(RVA = "0x137AC04", Offset = "0x137AC04", Length = "0x10")]
		[Token(Token = "0x60006EC")]
		public override int get_Count() { }

		[Address(RVA = "0x137AC14", Offset = "0x137AC14", Length = "0x8")]
		[Token(Token = "0x60006ED")]
		public override bool get_IsReadOnly() { }

		[Address(RVA = "0x137AC3C", Offset = "0x137AC3C", Length = "0x44")]
		[Token(Token = "0x60006F1")]
		public override JToken get_Item(int index) { }

		[Address(RVA = "0x137AAD8", Offset = "0x137AAD8", Length = "0x60")]
		[IteratorStateMachine(typeof(<GetEnumerator>d__1))]
		[Token(Token = "0x60006E5")]
		public override IEnumerator<JToken> GetEnumerator() { }

		[Address(RVA = "0x137A608", Offset = "0x137A608", Length = "0x10")]
		[Token(Token = "0x60006EE")]
		public override int IndexOf(JToken item) { }

		[Address(RVA = "0x137AC1C", Offset = "0x137AC1C", Length = "0x10")]
		[Token(Token = "0x60006EF")]
		public override void Insert(int index, JToken item) { }

		[Address(RVA = "0x137ABE8", Offset = "0x137ABE8", Length = "0x1C")]
		[Token(Token = "0x60006EB")]
		public override bool Remove(JToken item) { }

		[Address(RVA = "0x137AC2C", Offset = "0x137AC2C", Length = "0x10")]
		[Token(Token = "0x60006F0")]
		public override void RemoveAt(int index) { }

		[Address(RVA = "0x137AC80", Offset = "0x137AC80", Length = "0x44")]
		[Token(Token = "0x60006F2")]
		public override void set_Item(int index, JToken value) { }

		[Address(RVA = "0x137AB60", Offset = "0x137AB60", Length = "0x4")]
		[Token(Token = "0x60006E6")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000346")]
	private readonly JPropertyList _content; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000347")]
	private readonly string _name; //Field offset: 0x58

	[Token(Token = "0x1700012C")]
	protected virtual IList<JToken> ChildrenTokens
	{
		[Address(RVA = "0x137A244", Offset = "0x137A244", Length = "0x8")]
		[Token(Token = "0x60006D2")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700012D")]
	public string Name
	{
		[Address(RVA = "0x137A24C", Offset = "0x137A24C", Length = "0x8")]
		[DebuggerStepThrough]
		[Token(Token = "0x60006D3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700012F")]
	public virtual JTokenType Type
	{
		[Address(RVA = "0x137A86C", Offset = "0x137A86C", Length = "0x8")]
		[DebuggerStepThrough]
		[Token(Token = "0x60006E0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700012E")]
	public JToken Value
	{
		[Address(RVA = "0x1376FD0", Offset = "0x1376FD0", Length = "0x18")]
		[DebuggerStepThrough]
		[Token(Token = "0x60006D4")]
		 get { } //Length: 24
		[Address(RVA = "0x1378308", Offset = "0x1378308", Length = "0x80")]
		[Token(Token = "0x60006D5")]
		 set { } //Length: 128
	}

	[Address(RVA = "0x13786BC", Offset = "0x13786BC", Length = "0xEC")]
	[Token(Token = "0x60006E2")]
	public JProperty(string name, object content) { }

	[Address(RVA = "0x137A254", Offset = "0x137A254", Length = "0x88")]
	[Token(Token = "0x60006D6")]
	internal JProperty(JProperty other, JsonCloneSettings settings) { }

	[Address(RVA = "0x137745C", Offset = "0x137745C", Length = "0x94")]
	[Token(Token = "0x60006E1")]
	internal JProperty(string name) { }

	[Address(RVA = "0x137A754", Offset = "0x137A754", Length = "0xB0")]
	[Token(Token = "0x60006DE")]
	internal virtual void ClearItems() { }

	[Address(RVA = "0x137A804", Offset = "0x137A804", Length = "0x68")]
	[Token(Token = "0x60006DF")]
	internal virtual JToken CloneToken(JsonCloneSettings settings) { }

	[Address(RVA = "0x137A734", Offset = "0x137A734", Length = "0x20")]
	[NullableContext(2)]
	[Token(Token = "0x60006DD")]
	internal virtual bool ContainsItem(JToken item) { }

	[Address(RVA = "0x137A244", Offset = "0x137A244", Length = "0x8")]
	[Token(Token = "0x60006D2")]
	protected virtual IList<JToken> get_ChildrenTokens() { }

	[Address(RVA = "0x137A24C", Offset = "0x137A24C", Length = "0x8")]
	[DebuggerStepThrough]
	[Token(Token = "0x60006D3")]
	public string get_Name() { }

	[Address(RVA = "0x137A86C", Offset = "0x137A86C", Length = "0x8")]
	[DebuggerStepThrough]
	[Token(Token = "0x60006E0")]
	public virtual JTokenType get_Type() { }

	[Address(RVA = "0x1376FD0", Offset = "0x1376FD0", Length = "0x18")]
	[DebuggerStepThrough]
	[Token(Token = "0x60006D4")]
	public JToken get_Value() { }

	[Address(RVA = "0x137A2E4", Offset = "0x137A2E4", Length = "0x54")]
	[Token(Token = "0x60006D7")]
	internal virtual JToken GetItem(int index) { }

	[Address(RVA = "0x137A5DC", Offset = "0x137A5DC", Length = "0x2C")]
	[NullableContext(2)]
	[Token(Token = "0x60006DB")]
	internal virtual int IndexOfItem(JToken item) { }

	[Address(RVA = "0x137A618", Offset = "0x137A618", Length = "0x11C")]
	[NullableContext(2)]
	[Token(Token = "0x60006DC")]
	internal virtual bool InsertItem(int index, JToken item, bool skipParentCheck, bool copyAnnotations) { }

	[Address(RVA = "0x137A8F4", Offset = "0x137A8F4", Length = "0x1E4")]
	[Token(Token = "0x60006E4")]
	public static JProperty Load(JsonReader reader, JsonLoadSettings settings) { }

	[Address(RVA = "0x137A47C", Offset = "0x137A47C", Length = "0xB0")]
	[NullableContext(2)]
	[Token(Token = "0x60006D9")]
	internal virtual bool RemoveItem(JToken item) { }

	[Address(RVA = "0x137A52C", Offset = "0x137A52C", Length = "0xB0")]
	[Token(Token = "0x60006DA")]
	internal virtual void RemoveItemAt(int index) { }

	[Address(RVA = "0x1378308", Offset = "0x1378308", Length = "0x80")]
	[Token(Token = "0x60006D5")]
	public void set_Value(JToken value) { }

	[Address(RVA = "0x137A338", Offset = "0x137A338", Length = "0x144")]
	[NullableContext(2)]
	[Token(Token = "0x60006D8")]
	internal virtual void SetItem(int index, JToken item) { }

	[Address(RVA = "0x137A874", Offset = "0x137A874", Length = "0x80")]
	[Token(Token = "0x60006E3")]
	public virtual void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

}

