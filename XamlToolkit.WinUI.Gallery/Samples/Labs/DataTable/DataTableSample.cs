namespace XamlToolkit.WinUI.Gallery.Samples.Labs;

[SamplePage("DataTable", "Labs", "A DataTable header with DataRow rows that keeps columns aligned; also covers blank headers, hybrid headers, virtualization, tree tables and the classic Grid approach.", "XamlToolkit.Labs.WinUI", Order = 4, Icon = "ms-appx:///Assets/Icons/DataTable.png")]
[SampleSource("https://github.com/lgztx96/CommunityToolkit.WinUI/tree/master/XamlToolkit.Labs.WinUI/DataTable")]
[SamplePackage("XamlToolkit.Labs.WinUI", "XamlToolkit.Labs.WinUI.Native", "0.10.0-alpha")]
[SampleDoc("Samples/Labs/DataTable/DataTable.md")]
[SampleExample("Samples/Labs/DataTable/DataTable.Basic.toml", typeof(DataTableExample))]
[SampleExample("Samples/Labs/DataTable/DataTable.Hybrid.toml", typeof(DataTableHybridExample))]
[SampleExample("Samples/Labs/DataTable/DataTable.BlankHeader.toml", typeof(DataTableBlankHeaderExample))]
[SampleExample("Samples/Labs/DataTable/DataTable.Virtualization.toml", typeof(DataTableVirtualizationExample))]
[SampleExample("Samples/Labs/DataTable/DataTable.Tree.toml", typeof(TreeTableExample))]
public sealed partial class DataTableSample : SampleSectionPage
{
}
