namespace UnityEngine.Purchasing;

[Token(Token = "0x2000074")]
internal class UIFakeStore : FakeStore
{
	[CompilerGenerated]
	[Token(Token = "0x2000075")]
	private sealed class <>c
	{
		[Token(Token = "0x4000166")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000167")]
		public static Func<ProductDefinition, String> <>9__20_0; //Field offset: 0x8

		[Address(RVA = "0x18C8BC0", Offset = "0x18C8BC0", Length = "0x5C")]
		[Token(Token = "0x6000204")]
		private static <>c() { }

		[Address(RVA = "0x18C8C1C", Offset = "0x18C8C1C", Length = "0x8")]
		[Token(Token = "0x6000205")]
		public <>c() { }

		[Address(RVA = "0x18C8C24", Offset = "0x18C8C24", Length = "0x14")]
		[Token(Token = "0x6000206")]
		internal string <CreateFetchProductsQuestion>b__20_0(ProductDefinition pid) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000076")]
	private sealed class <>c__DisplayClass10_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000168")]
		public Action<Boolean, T> callback; //Field offset: 0x0

		[Address(RVA = "0xF6BDAC", Offset = "0xF6BDAC", Length = "0x8")]
		[Token(Token = "0x6000207")]
		public <>c__DisplayClass10_0`1() { }

		[Address(RVA = "0xF6BDB4", Offset = "0xF6BDB4", Length = "0x144")]
		[Token(Token = "0x6000208")]
		internal void <StartUI>b__0(bool result, int codeValue) { }

	}

	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000162")]
	private DialogRequest m_CurrentDialog; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000163")]
	private int m_LastSelectedDropdownIndex; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000164")]
	private GameObject m_UIFakeStoreWindowObject; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000165")]
	private GameObject m_EventSystem; //Field offset: 0xC0

	[Address(RVA = "0x18C3D90", Offset = "0x18C3D90", Length = "0x4")]
	[Token(Token = "0x60001F2")]
	public UIFakeStore(ICartValidator cartValidator, ILogger logger) { }

	[Address(RVA = "0x18C8BB8", Offset = "0x18C8BB8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000203")]
	private void <AddLifeCycleNotifierAndSetDestroyCallback>b__14_0() { }

	[Address(RVA = "0x18C81F4", Offset = "0x18C81F4", Length = "0xB4")]
	[Token(Token = "0x60001F7")]
	private void AddLifeCycleNotifierAndSetDestroyCallback(GameObject gameObject) { }

	[Address(RVA = "0x18C8B58", Offset = "0x18C8B58", Length = "0x58")]
	[Token(Token = "0x60001FF")]
	private void CancelButtonClicked() { }

	[Address(RVA = "0x18C8AC4", Offset = "0x18C8AC4", Length = "0x94")]
	[Token(Token = "0x6000201")]
	private void CloseDialog() { }

	[Address(RVA = "0x18C8348", Offset = "0x18C8348", Length = "0x6C")]
	[Token(Token = "0x60001F9")]
	private void ConfigureDialogWindow(UIFakeStoreWindow dialogWindow) { }

	[Address(RVA = "0x18C8610", Offset = "0x18C8610", Length = "0x140")]
	[Token(Token = "0x60001FA")]
	private void ConfigureDialogWindowCallbacks(UIFakeStoreWindow dialogWindow, bool assignCancelCallback, bool assignDropDownCallback) { }

	[Address(RVA = "0x18C83B4", Offset = "0x18C83B4", Length = "0x164")]
	[Token(Token = "0x60001FB")]
	private void CreateEventSystem(Transform rootTransform) { }

	[Address(RVA = "0x18C87E0", Offset = "0x18C87E0", Length = "0x21C")]
	[Token(Token = "0x60001FD")]
	private string CreateFetchProductsQuestion(ReadOnlyCollection<ProductDefinition> definitions) { }

	[Address(RVA = "0x18C8774", Offset = "0x18C8774", Length = "0x6C")]
	[Token(Token = "0x60001FC")]
	private string CreatePurchaseQuestion(ProductDefinition definition) { }

	[Address(RVA = "0x18C8BB0", Offset = "0x18C8BB0", Length = "0x8")]
	[Token(Token = "0x6000200")]
	private void DropdownValueChanged(int selectedItem) { }

	[Address(RVA = "0x18C82A8", Offset = "0x18C82A8", Length = "0xA0")]
	[Token(Token = "0x60001F8")]
	private void EnsureEventSystemCreated(Transform rootTransform) { }

	[Address(RVA = "0x18C80EC", Offset = "0x18C80EC", Length = "0x108")]
	[Token(Token = "0x60001F6")]
	private UIFakeStoreWindow GetOrCreateFakeStoreWindow() { }

	[Address(RVA = "0x18C7FC8", Offset = "0x18C7FC8", Length = "0x124")]
	[Token(Token = "0x60001F5")]
	private void InstantiateDialog() { }

	[Address(RVA = "0x18C7FB8", Offset = "0x18C7FB8", Length = "0x10")]
	[Token(Token = "0x6000202")]
	public bool IsShowingDialog() { }

	[Address(RVA = "0x18C89FC", Offset = "0x18C89FC", Length = "0xC8")]
	[Token(Token = "0x60001FE")]
	private void OkayButtonClicked() { }

	[Address(RVA = "0x18C7F08", Offset = "0x18C7F08", Length = "0xB0")]
	[Token(Token = "0x60001F4")]
	private bool StartUI(string queryText, string okayButtonText, string cancelButtonText, List<String> options, Action<Boolean, Int32> callback) { }

	[Address(RVA = "0xF5BDD0", Offset = "0xF5BDD0", Length = "0x780")]
	[Token(Token = "0x60001F3")]
	protected virtual bool StartUI(object model, DialogType dialogType, Action<Boolean, T> callback) { }

}

