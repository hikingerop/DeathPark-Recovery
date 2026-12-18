namespace System.Collections.ObjectModel;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(CollectionDebugView`1))]
[Token(Token = "0x200017F")]
public class ObservableCollection : Collection<T>, INotifyCollectionChanged, INotifyPropertyChanged
{
	[Token(Token = "0x2000180")]
	private sealed class SimpleMonitor : IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005A8")]
		internal int _busyCount; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005A9")]
		internal ObservableCollection<T> _collection; //Field offset: 0x0

		[Address(RVA = "0x104DA34", Offset = "0x104DA34", Length = "0x28")]
		[Token(Token = "0x6000947")]
		public SimpleMonitor(ObservableCollection<T> collection) { }

		[Address(RVA = "0x104DA5C", Offset = "0x104DA5C", Length = "0x20")]
		[Token(Token = "0x6000948")]
		public override void Dispose() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005A4")]
	private SimpleMonitor<T> _monitor; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005A5")]
	private int _blockReentrancyCount; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005A6")]
	private NotifyCollectionChangedEventHandler CollectionChanged; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005A7")]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x0

	[Token(Token = "0x14000003")]
	public override event NotifyCollectionChangedEventHandler CollectionChanged
	{
		[Address(RVA = "0x102815C", Offset = "0x102815C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000934")]
		 add { } //Length: 156
		[Address(RVA = "0x10281F8", Offset = "0x10281F8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000935")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000004")]
	protected override event PropertyChangedEventHandler PropertyChanged
	{
		[Address(RVA = "0x102884C", Offset = "0x102884C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600093B")]
		 add { } //Length: 156
		[Address(RVA = "0x10288E8", Offset = "0x10288E8", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600093C")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000002")]
	private override event PropertyChangedEventHandler System.ComponentModel.INotifyPropertyChanged.PropertyChanged
	{
		[Address(RVA = "0x102813C", Offset = "0x102813C", Length = "0x10")]
		[Token(Token = "0x6000932")]
		private add { } //Length: 16
		[Address(RVA = "0x102814C", Offset = "0x102814C", Length = "0x10")]
		[Token(Token = "0x6000933")]
		private remove { } //Length: 16
	}

	[Address(RVA = "0x102812C", Offset = "0x102812C", Length = "0x10")]
	[Token(Token = "0x6000931")]
	public ObservableCollection`1() { }

	[Address(RVA = "0x102815C", Offset = "0x102815C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000934")]
	public override void add_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[Address(RVA = "0x102884C", Offset = "0x102884C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600093B")]
	protected override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	[Address(RVA = "0x1028A30", Offset = "0x1028A30", Length = "0x88")]
	[Token(Token = "0x600093E")]
	protected void CheckReentrancy() { }

	[Address(RVA = "0x1028294", Offset = "0x1028294", Length = "0x5C")]
	[Token(Token = "0x6000936")]
	protected virtual void ClearItems() { }

	[Address(RVA = "0x1028D24", Offset = "0x1028D24", Length = "0x64")]
	[Token(Token = "0x6000944")]
	private SimpleMonitor<T> EnsureMonitorInitialized() { }

	[Address(RVA = "0x1028458", Offset = "0x1028458", Length = "0x194")]
	[Token(Token = "0x6000938")]
	protected virtual void InsertItem(int index, T item) { }

	[Address(RVA = "0x1028984", Offset = "0x1028984", Length = "0xAC")]
	[Token(Token = "0x600093D")]
	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e) { }

	[Address(RVA = "0x1028C20", Offset = "0x1028C20", Length = "0x98")]
	[Token(Token = "0x6000942")]
	private void OnCollectionChanged(NotifyCollectionChangedAction action, object oldItem, object newItem, int index) { }

	[Address(RVA = "0x1028B90", Offset = "0x1028B90", Length = "0x90")]
	[Token(Token = "0x6000941")]
	private void OnCollectionChanged(NotifyCollectionChangedAction action, object item, int index) { }

	[Address(RVA = "0x1028CB8", Offset = "0x1028CB8", Length = "0x6C")]
	[Token(Token = "0x6000943")]
	private void OnCollectionReset() { }

	[Address(RVA = "0x1028AB8", Offset = "0x1028AB8", Length = "0x6C")]
	[Token(Token = "0x600093F")]
	private void OnCountPropertyChanged() { }

	[Address(RVA = "0x1028DBC", Offset = "0x1028DBC", Length = "0x18")]
	[OnDeserialized]
	[Token(Token = "0x6000946")]
	private void OnDeserialized(StreamingContext context) { }

	[Address(RVA = "0x1028B24", Offset = "0x1028B24", Length = "0x6C")]
	[Token(Token = "0x6000940")]
	private void OnIndexerPropertyChanged() { }

	[Address(RVA = "0x1028824", Offset = "0x1028824", Length = "0x28")]
	[Token(Token = "0x600093A")]
	protected override void OnPropertyChanged(PropertyChangedEventArgs e) { }

	[Address(RVA = "0x1028D88", Offset = "0x1028D88", Length = "0x34")]
	[OnSerializing]
	[Token(Token = "0x6000945")]
	private void OnSerializing(StreamingContext context) { }

	[Address(RVA = "0x10281F8", Offset = "0x10281F8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000935")]
	public override void remove_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[Address(RVA = "0x10288E8", Offset = "0x10288E8", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600093C")]
	protected override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	[Address(RVA = "0x10282F0", Offset = "0x10282F0", Length = "0x168")]
	[Token(Token = "0x6000937")]
	protected virtual void RemoveItem(int index) { }

	[Address(RVA = "0x10285EC", Offset = "0x10285EC", Length = "0x238")]
	[Token(Token = "0x6000939")]
	protected virtual void SetItem(int index, T item) { }

	[Address(RVA = "0x102813C", Offset = "0x102813C", Length = "0x10")]
	[Token(Token = "0x6000932")]
	private override void System.ComponentModel.INotifyPropertyChanged.add_PropertyChanged(PropertyChangedEventHandler value) { }

	[Address(RVA = "0x102814C", Offset = "0x102814C", Length = "0x10")]
	[Token(Token = "0x6000933")]
	private override void System.ComponentModel.INotifyPropertyChanged.remove_PropertyChanged(PropertyChangedEventHandler value) { }

}

