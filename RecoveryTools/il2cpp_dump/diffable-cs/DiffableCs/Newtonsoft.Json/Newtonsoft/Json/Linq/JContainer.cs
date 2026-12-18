namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000DF")]
public abstract class JContainer : JToken, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable, IBindingList, ICollection, IList, INotifyCollectionChanged
{
	[FieldOffset(Offset = "0x30")]
	[Nullable(2)]
	[Token(Token = "0x4000337")]
	internal ListChangedEventHandler _listChanged; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Nullable(2)]
	[Token(Token = "0x4000338")]
	internal NotifyCollectionChangedEventHandler _collectionChanged; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Nullable(2)]
	[Token(Token = "0x4000339")]
	private object _syncRoot; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400033A")]
	private bool _busy; //Field offset: 0x48

	[Nullable(2)]
	[Token(Token = "0x14000003")]
	public override event NotifyCollectionChangedEventHandler CollectionChanged
	{
		[Address(RVA = "0x13742FC", Offset = "0x13742FC", Length = "0x80")]
		[NullableContext(2)]
		[Token(Token = "0x6000655")]
		 add { } //Length: 128
		[Address(RVA = "0x137437C", Offset = "0x137437C", Length = "0x80")]
		[NullableContext(2)]
		[Token(Token = "0x6000656")]
		 remove { } //Length: 128
	}

	[Token(Token = "0x17000118")]
	protected abstract IList<JToken> ChildrenTokens
	{
		[Token(Token = "0x6000657")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000121")]
	public override int Count
	{
		[Address(RVA = "0x1376698", Offset = "0x1376698", Length = "0xB4")]
		[Token(Token = "0x6000690")]
		 get { } //Length: 180
	}

	[Nullable(2)]
	[Token(Token = "0x1700011A")]
	public virtual JToken First
	{
		[Address(RVA = "0x1374A68", Offset = "0x1374A68", Length = "0x13C")]
		[NullableContext(2)]
		[Token(Token = "0x600065E")]
		 get { } //Length: 316
	}

	[Token(Token = "0x17000119")]
	public virtual bool HasValues
	{
		[Address(RVA = "0x13749A8", Offset = "0x13749A8", Length = "0xC0")]
		[Token(Token = "0x600065D")]
		 get { } //Length: 192
	}

	[Nullable(2)]
	[Token(Token = "0x1700011B")]
	public virtual JToken Last
	{
		[Address(RVA = "0x1374BA4", Offset = "0x1374BA4", Length = "0x13C")]
		[NullableContext(2)]
		[Token(Token = "0x600065F")]
		 get { } //Length: 316
	}

	[Token(Token = "0x1700011D")]
	private override bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.IsReadOnly
	{
		[Address(RVA = "0x13775F8", Offset = "0x13775F8", Length = "0x8")]
		[Token(Token = "0x6000681")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700011C")]
	private override JToken System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.Item
	{
		[Address(RVA = "0x1377598", Offset = "0x1377598", Length = "0x10")]
		[Token(Token = "0x600067B")]
		private get { } //Length: 16
		[Address(RVA = "0x13775A8", Offset = "0x13775A8", Length = "0x10")]
		[Token(Token = "0x600067C")]
		private set { } //Length: 16
	}

	[Token(Token = "0x17000122")]
	private override bool System.Collections.ICollection.IsSynchronized
	{
		[Address(RVA = "0x1377884", Offset = "0x1377884", Length = "0x8")]
		[Token(Token = "0x6000691")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000123")]
	private override object System.Collections.ICollection.SyncRoot
	{
		[Address(RVA = "0x137788C", Offset = "0x137788C", Length = "0x74")]
		[Token(Token = "0x6000692")]
		private get { } //Length: 116
	}

	[Token(Token = "0x1700011E")]
	private override bool System.Collections.IList.IsFixedSize
	{
		[Address(RVA = "0x13777D0", Offset = "0x13777D0", Length = "0x8")]
		[Token(Token = "0x6000689")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700011F")]
	private override bool System.Collections.IList.IsReadOnly
	{
		[Address(RVA = "0x13777D8", Offset = "0x13777D8", Length = "0x8")]
		[Token(Token = "0x600068A")]
		private get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x17000120")]
	private override object System.Collections.IList.Item
	{
		[Address(RVA = "0x1377824", Offset = "0x1377824", Length = "0x10")]
		[NullableContext(2)]
		[Token(Token = "0x600068D")]
		private get { } //Length: 16
		[Address(RVA = "0x1377834", Offset = "0x1377834", Length = "0x40")]
		[NullableContext(2)]
		[Token(Token = "0x600068E")]
		private set { } //Length: 64
	}

	[Address(RVA = "0x1373140", Offset = "0x1373140", Length = "0x58")]
	[Token(Token = "0x6000658")]
	internal JContainer() { }

	[Address(RVA = "0x1373228", Offset = "0x1373228", Length = "0x338")]
	[Token(Token = "0x6000659")]
	internal JContainer(JContainer other, JsonCloneSettings settings) { }

	[Address(RVA = "0x1376868", Offset = "0x1376868", Length = "0xD0")]
	[NullableContext(2)]
	[Token(Token = "0x600066F")]
	public override void Add(object content) { }

	[Address(RVA = "0x13742FC", Offset = "0x13742FC", Length = "0x80")]
	[NullableContext(2)]
	[Token(Token = "0x6000655")]
	public override void add_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[Address(RVA = "0x1376A08", Offset = "0x1376A08", Length = "0xD0")]
	[Token(Token = "0x6000671")]
	internal void AddAndSkipParentCheck(JToken token) { }

	[Address(RVA = "0x13747F8", Offset = "0x13747F8", Length = "0xA0")]
	[Token(Token = "0x600065A")]
	internal void CheckReentrancy() { }

	[Address(RVA = "0x1374CE0", Offset = "0x1374CE0", Length = "0x74")]
	[Token(Token = "0x6000660")]
	public virtual JEnumerable<JToken> Children() { }

	[Address(RVA = "0x1375E40", Offset = "0x1375E40", Length = "0x3D0")]
	[Token(Token = "0x6000669")]
	internal override void ClearItems() { }

	[Address(RVA = "0x1376274", Offset = "0x1376274", Length = "0x24")]
	[NullableContext(2)]
	[Token(Token = "0x600066B")]
	internal override bool ContainsItem(JToken item) { }

	[Address(RVA = "0x1376298", Offset = "0x1376298", Length = "0x400")]
	[Token(Token = "0x600066C")]
	internal override void CopyItemsTo(Array array, int arrayIndex) { }

	[Address(RVA = "0x1376AD8", Offset = "0x1376AD8", Length = "0xB4")]
	[Token(Token = "0x6000673")]
	internal static JToken CreateFromContent(object content) { }

	[Address(RVA = "0x1374E2C", Offset = "0x1374E2C", Length = "0xF8")]
	[Token(Token = "0x6000662")]
	internal JToken EnsureParentToken(JToken item, bool skipParentCheck, bool copyAnnotations) { }

	[Address(RVA = "0x1377610", Offset = "0x1377610", Length = "0xBC")]
	[NullableContext(2)]
	[Token(Token = "0x6000683")]
	private JToken EnsureValue(object value) { }

	[Token(Token = "0x6000657")]
	protected abstract IList<JToken> get_ChildrenTokens() { }

	[Address(RVA = "0x1376698", Offset = "0x1376698", Length = "0xB4")]
	[Token(Token = "0x6000690")]
	public override int get_Count() { }

	[Address(RVA = "0x1374A68", Offset = "0x1374A68", Length = "0x13C")]
	[NullableContext(2)]
	[Token(Token = "0x600065E")]
	public virtual JToken get_First() { }

	[Address(RVA = "0x13749A8", Offset = "0x13749A8", Length = "0xC0")]
	[Token(Token = "0x600065D")]
	public virtual bool get_HasValues() { }

	[Address(RVA = "0x1374BA4", Offset = "0x1374BA4", Length = "0x13C")]
	[NullableContext(2)]
	[Token(Token = "0x600065F")]
	public virtual JToken get_Last() { }

	[Address(RVA = "0x1375828", Offset = "0x1375828", Length = "0xBC")]
	[Token(Token = "0x6000667")]
	internal override JToken GetItem(int index) { }

	[NullableContext(2)]
	[Token(Token = "0x6000663")]
	internal abstract int IndexOfItem(JToken item) { }

	[Address(RVA = "0x1374F94", Offset = "0x1374F94", Length = "0x3F4")]
	[NullableContext(2)]
	[Token(Token = "0x6000664")]
	internal override bool InsertItem(int index, JToken item, bool skipParentCheck, bool copyAnnotations) { }

	[Address(RVA = "0x1374D54", Offset = "0x1374D54", Length = "0xD8")]
	[NullableContext(2)]
	[Token(Token = "0x6000661")]
	internal bool IsMultiContent(object content) { }

	[Address(RVA = "0x1375D90", Offset = "0x1375D90", Length = "0xB0")]
	[Token(Token = "0x600066D")]
	internal static bool IsTokenUnchanged(JToken currentValue, JToken newValue) { }

	[Address(RVA = "0x1374920", Offset = "0x1374920", Length = "0x88")]
	[Token(Token = "0x600065C")]
	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e) { }

	[Address(RVA = "0x1374898", Offset = "0x1374898", Length = "0x88")]
	[Token(Token = "0x600065B")]
	protected override void OnListChanged(ListChangedEventArgs e) { }

	[Address(RVA = "0x1376BCC", Offset = "0x1376BCC", Length = "0x404")]
	[Token(Token = "0x6000676")]
	internal void ReadContentFrom(JsonReader r, JsonLoadSettings settings) { }

	[Address(RVA = "0x13770F4", Offset = "0x13770F4", Length = "0x1D4")]
	[NullableContext(2)]
	[Token(Token = "0x6000677")]
	private static JProperty ReadProperty(JsonReader r, JsonLoadSettings settings, IJsonLineInfo lineInfo, JContainer parent) { }

	[Address(RVA = "0x137399C", Offset = "0x137399C", Length = "0x15C")]
	[Token(Token = "0x6000675")]
	internal void ReadTokenFrom(JsonReader reader, JsonLoadSettings options) { }

	[Address(RVA = "0x137437C", Offset = "0x137437C", Length = "0x80")]
	[NullableContext(2)]
	[Token(Token = "0x6000656")]
	public override void remove_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[Address(RVA = "0x1376BBC", Offset = "0x1376BBC", Length = "0x10")]
	[Token(Token = "0x6000674")]
	public void RemoveAll() { }

	[Address(RVA = "0x13757D4", Offset = "0x13757D4", Length = "0x54")]
	[NullableContext(2)]
	[Token(Token = "0x6000666")]
	internal override bool RemoveItem(JToken item) { }

	[Address(RVA = "0x1375388", Offset = "0x1375388", Length = "0x44C")]
	[Token(Token = "0x6000665")]
	internal override void RemoveItemAt(int index) { }

	[Address(RVA = "0x1376210", Offset = "0x1376210", Length = "0x64")]
	[Token(Token = "0x600066A")]
	internal override void ReplaceItem(JToken existing, JToken replacement) { }

	[Address(RVA = "0x13758E4", Offset = "0x13758E4", Length = "0x4AC")]
	[NullableContext(2)]
	[Token(Token = "0x6000668")]
	internal override void SetItem(int index, JToken item) { }

	[Address(RVA = "0x13775B8", Offset = "0x13775B8", Length = "0x10")]
	[Token(Token = "0x600067D")]
	private override void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Add(JToken item) { }

	[Address(RVA = "0x13775C8", Offset = "0x13775C8", Length = "0x10")]
	[Token(Token = "0x600067E")]
	private override void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Clear() { }

	[Address(RVA = "0x13775D8", Offset = "0x13775D8", Length = "0x10")]
	[Token(Token = "0x600067F")]
	private override bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Contains(JToken item) { }

	[Address(RVA = "0x13775E8", Offset = "0x13775E8", Length = "0x10")]
	[Token(Token = "0x6000680")]
	private override void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.CopyTo(JToken[] array, int arrayIndex) { }

	[Address(RVA = "0x13775F8", Offset = "0x13775F8", Length = "0x8")]
	[Token(Token = "0x6000681")]
	private override bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.get_IsReadOnly() { }

	[Address(RVA = "0x1377600", Offset = "0x1377600", Length = "0x10")]
	[Token(Token = "0x6000682")]
	private override bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Remove(JToken item) { }

	[Address(RVA = "0x1377598", Offset = "0x1377598", Length = "0x10")]
	[Token(Token = "0x600067B")]
	private override JToken System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.get_Item(int index) { }

	[Address(RVA = "0x1377560", Offset = "0x1377560", Length = "0x10")]
	[Token(Token = "0x6000678")]
	private override int System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.IndexOf(JToken item) { }

	[Address(RVA = "0x1377570", Offset = "0x1377570", Length = "0x18")]
	[Token(Token = "0x6000679")]
	private override void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.Insert(int index, JToken item) { }

	[Address(RVA = "0x1377588", Offset = "0x1377588", Length = "0x10")]
	[Token(Token = "0x600067A")]
	private override void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.RemoveAt(int index) { }

	[Address(RVA = "0x13775A8", Offset = "0x13775A8", Length = "0x10")]
	[Token(Token = "0x600067C")]
	private override void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.set_Item(int index, JToken value) { }

	[Address(RVA = "0x1377874", Offset = "0x1377874", Length = "0x10")]
	[Token(Token = "0x600068F")]
	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	[Address(RVA = "0x1377884", Offset = "0x1377884", Length = "0x8")]
	[Token(Token = "0x6000691")]
	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	[Address(RVA = "0x137788C", Offset = "0x137788C", Length = "0x74")]
	[Token(Token = "0x6000692")]
	private override object System.Collections.ICollection.get_SyncRoot() { }

	[Address(RVA = "0x13776CC", Offset = "0x13776CC", Length = "0x44")]
	[NullableContext(2)]
	[Token(Token = "0x6000684")]
	private override int System.Collections.IList.Add(object value) { }

	[Address(RVA = "0x1377710", Offset = "0x1377710", Length = "0x10")]
	[Token(Token = "0x6000685")]
	private override void System.Collections.IList.Clear() { }

	[Address(RVA = "0x1377720", Offset = "0x1377720", Length = "0x34")]
	[NullableContext(2)]
	[Token(Token = "0x6000686")]
	private override bool System.Collections.IList.Contains(object value) { }

	[Address(RVA = "0x13777D0", Offset = "0x13777D0", Length = "0x8")]
	[Token(Token = "0x6000689")]
	private override bool System.Collections.IList.get_IsFixedSize() { }

	[Address(RVA = "0x13777D8", Offset = "0x13777D8", Length = "0x8")]
	[Token(Token = "0x600068A")]
	private override bool System.Collections.IList.get_IsReadOnly() { }

	[Address(RVA = "0x1377824", Offset = "0x1377824", Length = "0x10")]
	[NullableContext(2)]
	[Token(Token = "0x600068D")]
	private override object System.Collections.IList.get_Item(int index) { }

	[Address(RVA = "0x1377754", Offset = "0x1377754", Length = "0x34")]
	[NullableContext(2)]
	[Token(Token = "0x6000687")]
	private override int System.Collections.IList.IndexOf(object value) { }

	[Address(RVA = "0x1377788", Offset = "0x1377788", Length = "0x48")]
	[NullableContext(2)]
	[Token(Token = "0x6000688")]
	private override void System.Collections.IList.Insert(int index, object value) { }

	[Address(RVA = "0x13777E0", Offset = "0x13777E0", Length = "0x34")]
	[NullableContext(2)]
	[Token(Token = "0x600068B")]
	private override void System.Collections.IList.Remove(object value) { }

	[Address(RVA = "0x1377814", Offset = "0x1377814", Length = "0x10")]
	[Token(Token = "0x600068C")]
	private override void System.Collections.IList.RemoveAt(int index) { }

	[Address(RVA = "0x1377834", Offset = "0x1377834", Length = "0x40")]
	[NullableContext(2)]
	[Token(Token = "0x600068E")]
	private override void System.Collections.IList.set_Item(int index, object value) { }

	[Address(RVA = "0x1376938", Offset = "0x1376938", Length = "0xD0")]
	[NullableContext(2)]
	[Token(Token = "0x6000670")]
	internal bool TryAdd(object content) { }

	[Address(RVA = "0x1374490", Offset = "0x1374490", Length = "0x368")]
	[NullableContext(2)]
	[Token(Token = "0x6000672")]
	internal bool TryAddInternal(int index, object content, bool skipParentCheck, bool copyAnnotations) { }

	[Address(RVA = "0x137674C", Offset = "0x137674C", Length = "0x11C")]
	[Token(Token = "0x600066E")]
	internal override void ValidateToken(JToken o, JToken existing) { }

}

