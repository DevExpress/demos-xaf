using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.ExpressApp.Demos;
using DevExpress.ExpressApp.Editors;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;

namespace FeatureCenter.Module.PropertyEditors {
    [NavigationItem(Captions.PropertyEditorsGroup)]
    [ImageName("PropertyEditors.Demo_Spreadsheet_Properties")]
    [Hint(Hints.SpreadsheetPropertiesHint)]
    [System.ComponentModel.DisplayName("Spreadsheet Properties")]
    public class SpreadsheetProperties : NamedBaseObject {
        private byte[] spreadsheetEditor;
        private byte[] spreadsheetEditorWithBars;
        public SpreadsheetProperties(Session session) : base(session) {
        }        
        [EditorAlias(EditorAliases.SpreadsheetPropertyEditor)]
        public byte[] SpreadsheetEditorWithBars {
            get { return spreadsheetEditorWithBars; }
            set { SetPropertyValue(nameof(SpreadsheetEditorWithBars), ref spreadsheetEditorWithBars, value); }
        }
        [EditorAlias(EditorAliases.SpreadsheetPropertyEditor)]        
        public byte[] SpreadsheetEditorWithoutBars {
            get { return spreadsheetEditor; }
            set { SetPropertyValue(nameof(SpreadsheetEditorWithoutBars), ref spreadsheetEditor, value); }
        }
    }
}
