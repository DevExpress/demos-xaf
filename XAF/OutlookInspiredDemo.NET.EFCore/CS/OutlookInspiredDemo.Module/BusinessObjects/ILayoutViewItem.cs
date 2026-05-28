namespace OutlookInspiredDemo.Module.BusinessObjects {
    public interface ILayoutViewItem {
        string CardHeader { get; }
        string CardFooter { get; } 
        byte[] CardImage { get; }
        IReadOnlyDictionary<string, string> CardInfoItems { get; }
    }
}
