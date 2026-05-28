namespace OutlookInspiredDemo.Win.Features.Customers
{
    partial class CustomerStoreView
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gridControl1 = new DevExpress.XtraGrid.GridControl();
            layoutView1 = new DevExpress.XtraGrid.Views.Layout.LayoutView();
            gridColumnEmblemLargeImage = new DevExpress.XtraGrid.Columns.LayoutViewColumn();
            layoutViewField_gridColumnEmblemLargeImage = new DevExpress.XtraGrid.Views.Layout.LayoutViewField();
            gridColumnEmblemCityName = new DevExpress.XtraGrid.Columns.LayoutViewColumn();
            layoutViewField_gridColumnEmblemCityName = new DevExpress.XtraGrid.Views.Layout.LayoutViewField();
            gridColumnAddressLine = new DevExpress.XtraGrid.Columns.LayoutViewColumn();
            layoutViewField_gridColumnAddressLine = new DevExpress.XtraGrid.Views.Layout.LayoutViewField();
            layoutViewCard1 = new DevExpress.XtraGrid.Views.Layout.LayoutViewCard();
            item1 = new DevExpress.XtraLayout.EmptySpaceItem();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutViewField_gridColumnEmblemLargeImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutViewField_gridColumnEmblemCityName).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutViewField_gridColumnAddressLine).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutViewCard1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)item1).BeginInit();
            SuspendLayout();
            // 
            // gridControl1
            // 
            gridControl1.Dock = DockStyle.Fill;
            gridControl1.EmbeddedNavigator.Margin = new Padding(2);
            gridControl1.Location = new Point(0, 0);
            gridControl1.MainView = layoutView1;
            gridControl1.Margin = new Padding(2);
            gridControl1.Name = "gridControl1";
            gridControl1.Size = new Size(1032, 861);
            gridControl1.TabIndex = 0;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { layoutView1 });
            // 
            // layoutView1
            // 
            layoutView1.CardMinSize = new Size(196, 173);
            layoutView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.LayoutViewColumn[] { gridColumnEmblemLargeImage, gridColumnEmblemCityName, gridColumnAddressLine });
            layoutView1.DetailHeight = 280;
            layoutView1.GridControl = gridControl1;
            layoutView1.Name = "layoutView1";
            layoutView1.OptionsBehavior.AllowExpandCollapse = false;
            layoutView1.OptionsBehavior.AllowRuntimeCustomization = false;
            layoutView1.OptionsBehavior.Editable = false;
            layoutView1.OptionsBehavior.ReadOnly = true;
            layoutView1.OptionsFilter.AllowFilterEditor = false;
            layoutView1.OptionsView.AllowHotTrackFields = false;
            layoutView1.OptionsView.FocusRectStyle = DevExpress.XtraGrid.Views.Layout.FocusRectStyle.None;
            layoutView1.OptionsView.ShowCardCaption = false;
            layoutView1.OptionsView.ShowHeaderPanel = false;
            layoutView1.OptionsView.ViewMode = DevExpress.XtraGrid.Views.Layout.LayoutViewMode.MultiRow;
            layoutView1.TemplateCard = layoutViewCard1;
            // 
            // gridColumnEmblemLargeImage
            // 
            gridColumnEmblemLargeImage.Caption = "image";
            gridColumnEmblemLargeImage.FieldName = "Emblem.LargeImage";
            gridColumnEmblemLargeImage.LayoutViewField = layoutViewField_gridColumnEmblemLargeImage;
            gridColumnEmblemLargeImage.MinWidth = 24;
            gridColumnEmblemLargeImage.Name = "gridColumnEmblemLargeImage";
            gridColumnEmblemLargeImage.OptionsColumn.AllowEdit = false;
            gridColumnEmblemLargeImage.OptionsColumn.AllowFocus = false;
            gridColumnEmblemLargeImage.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            gridColumnEmblemLargeImage.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            gridColumnEmblemLargeImage.OptionsFilter.AllowAutoFilter = false;
            gridColumnEmblemLargeImage.OptionsFilter.AllowFilter = false;
            gridColumnEmblemLargeImage.Width = 90;
            // 
            // layoutViewField_gridColumnEmblemLargeImage
            // 
            layoutViewField_gridColumnEmblemLargeImage.EditorPreferredWidth = 169;
            layoutViewField_gridColumnEmblemLargeImage.Location = new Point(0, 0);
            layoutViewField_gridColumnEmblemLargeImage.Name = "layoutViewField_gridColumnEmblemLargeImage";
            layoutViewField_gridColumnEmblemLargeImage.Size = new Size(173, 24);
            layoutViewField_gridColumnEmblemLargeImage.TextVisible = false;
            // 
            // gridColumnEmblemCityName
            // 
            gridColumnEmblemCityName.AppearanceCell.Options.UseTextOptions = true;
            gridColumnEmblemCityName.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gridColumnEmblemCityName.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            gridColumnEmblemCityName.Caption = "City";
            gridColumnEmblemCityName.FieldName = "Emblem.CityName";
            gridColumnEmblemCityName.LayoutViewField = layoutViewField_gridColumnEmblemCityName;
            gridColumnEmblemCityName.MinWidth = 24;
            gridColumnEmblemCityName.Name = "gridColumnEmblemCityName";
            gridColumnEmblemCityName.OptionsColumn.AllowEdit = false;
            gridColumnEmblemCityName.OptionsColumn.AllowFocus = false;
            gridColumnEmblemCityName.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            gridColumnEmblemCityName.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            gridColumnEmblemCityName.OptionsFilter.AllowAutoFilter = false;
            gridColumnEmblemCityName.OptionsFilter.AllowFilter = false;
            gridColumnEmblemCityName.Width = 90;
            // 
            // layoutViewField_gridColumnEmblemCityName
            // 
            layoutViewField_gridColumnEmblemCityName.AppearanceItemCaption.Options.UseTextOptions = true;
            layoutViewField_gridColumnEmblemCityName.AppearanceItemCaption.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            layoutViewField_gridColumnEmblemCityName.EditorPreferredWidth = 177;
            layoutViewField_gridColumnEmblemCityName.Location = new Point(0, 24);
            layoutViewField_gridColumnEmblemCityName.Name = "layoutViewField_gridColumnEmblemCityName";
            layoutViewField_gridColumnEmblemCityName.Size = new Size(183, 26);
            layoutViewField_gridColumnEmblemCityName.TextVisible = false;
            // 
            // gridColumnAddressLine
            // 
            gridColumnAddressLine.AppearanceCell.Options.UseTextOptions = true;
            gridColumnAddressLine.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gridColumnAddressLine.AppearanceCell.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            gridColumnAddressLine.Caption = "Address";
            gridColumnAddressLine.FieldName = "AddressLine";
            gridColumnAddressLine.LayoutViewField = layoutViewField_gridColumnAddressLine;
            gridColumnAddressLine.MinWidth = 24;
            gridColumnAddressLine.Name = "gridColumnAddressLine";
            gridColumnAddressLine.OptionsColumn.AllowEdit = false;
            gridColumnAddressLine.OptionsColumn.AllowFocus = false;
            gridColumnAddressLine.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            gridColumnAddressLine.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            gridColumnAddressLine.OptionsFilter.AllowAutoFilter = false;
            gridColumnAddressLine.OptionsFilter.AllowFilter = false;
            gridColumnAddressLine.Width = 90;
            // 
            // layoutViewField_gridColumnAddressLine
            // 
            layoutViewField_gridColumnAddressLine.AppearanceItemCaption.Options.UseTextOptions = true;
            layoutViewField_gridColumnAddressLine.AppearanceItemCaption.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            layoutViewField_gridColumnAddressLine.EditorPreferredWidth = 177;
            layoutViewField_gridColumnAddressLine.Location = new Point(0, 50);
            layoutViewField_gridColumnAddressLine.Name = "layoutViewField_gridColumnAddressLine";
            layoutViewField_gridColumnAddressLine.Size = new Size(183, 26);
            layoutViewField_gridColumnAddressLine.TextVisible = false;
            // 
            // layoutViewCard1
            // 
            layoutViewCard1.CustomizationFormText = "TemplateCard";
            layoutViewCard1.GroupBordersVisible = false;
            layoutViewCard1.HeaderButtonsLocation = DevExpress.Utils.GroupElementLocation.AfterText;
            layoutViewCard1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutViewField_gridColumnEmblemLargeImage, layoutViewField_gridColumnEmblemCityName, layoutViewField_gridColumnAddressLine, item1 });
            layoutViewCard1.Name = "layoutViewTemplateCard";
            layoutViewCard1.OptionsItemText.TextToControlDistance = 5;
            layoutViewCard1.Text = "TemplateCard";
            // 
            // item1
            // 
            item1.CustomizationFormText = "item1";
            item1.Location = new Point(173, 0);
            item1.Name = "item1";
            item1.Size = new Size(10, 24);
            // 
            // labelControl1
            // 
            labelControl1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal;
            labelControl1.Dock = DockStyle.Bottom;
            labelControl1.LineLocation = DevExpress.XtraEditors.LineLocation.Top;
            labelControl1.LineVisible = true;
            labelControl1.Location = new Point(0, 861);
            labelControl1.Margin = new Padding(2);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new Size(75, 19);
            labelControl1.TabIndex = 3;
            labelControl1.Text = "labelControl1";
            // 
            // CustomerStoreView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(gridControl1);
            Controls.Add(labelControl1);
            Margin = new Padding(2);
            Name = "CustomerStoreView";
            Size = new Size(1032, 880);
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutViewField_gridColumnEmblemLargeImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutViewField_gridColumnEmblemCityName).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutViewField_gridColumnAddressLine).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutViewCard1).EndInit();
            ((System.ComponentModel.ISupportInitialize)item1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Layout.LayoutView layoutView1;
        private DevExpress.XtraGrid.Columns.LayoutViewColumn gridColumnEmblemLargeImage;
        private DevExpress.XtraGrid.Columns.LayoutViewColumn gridColumnEmblemCityName;
        private DevExpress.XtraGrid.Columns.LayoutViewColumn gridColumnAddressLine;
        private DevExpress.XtraGrid.Views.Layout.LayoutViewField layoutViewField_gridColumnEmblemLargeImage;
        private DevExpress.XtraGrid.Views.Layout.LayoutViewField layoutViewField_gridColumnEmblemCityName;
        private DevExpress.XtraGrid.Views.Layout.LayoutViewField layoutViewField_gridColumnAddressLine;
        private DevExpress.XtraGrid.Views.Layout.LayoutViewCard layoutViewCard1;
        private DevExpress.XtraLayout.EmptySpaceItem item1;
        private DevExpress.XtraEditors.LabelControl labelControl1;
    }
}
