using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using OutlookInspiredDemo.Win.Editors.GridListEditor;


namespace OutlookInspiredDemo.Win.Editors{

    
    public partial class ColumnViewUserControl : UserControl, IColumnViewUserControl{
        public ColumnView ColumnView=>(ColumnView)Controls.OfType<GridControl>().FirstOrDefault()?.MainView;
        public ColumnViewUserControl() => Load += OnLoad;

        private void OnLoad(object sender, EventArgs e) {
            if (ColumnView == null) return;
            ColumnView.ColumnFilterChanged += (_, _) => OnDataSourceOrFilterChanged();
            ColumnView.DataSourceChanged += (_, _) => OnDataSourceOrFilterChanged();
            ColumnView.DataError+=(_, args) => throw new AggregateException(args.DataException.Message,args.DataException);
            OnDataSourceOrFilterChanged();
        }
        
        protected virtual void OnDataSourceOrFilterChanged(){
            
        }
        
    }
}
