using System;
using System.Collections.Generic;
using System.Text;
using DevExpress.ExpressApp.ConditionalAppearance;
using System.Drawing;
using DevExpress.Persistent.Base;
using DevExpress.ExpressApp.Demos;
using DevExpress.ExpressApp;
using DevExpress.Xpo;

#if NET
using FontStyleType = DevExpress.Drawing.DXFontStyle;
#else
using FontStyleType = System.Drawing.FontStyle;
#endif

namespace FeatureCenter.Module.ConditionalAppearance {
    [ImageName("ConditionalAppearance.ConditionalAppearance")]
    [NavigationItem(Captions.ConditionalAppearanceGroup)]
    [System.ComponentModel.DisplayName(Captions.ConditionalAppearance_Formatting_LayoutItem)]
    [Hint(Hints.ConditionalAppearance_LayoutItemAppearanceObjectHint, ViewType.Any)]
    [Appearance("TargetFormattingProperty.GroupCaption.Red", AppearanceItemType.LayoutItem, "StartsWith(TargetFormattingProperty, 'Red group caption')", TargetItems = "LayoutGroup", FontColor = "Red")]
    public class LayoutItemAppearanceObject : NamedBaseObject {
        private string targetProperty;
        private FontStyleType fontStyle;
        private Severity severity = Severity.Moderate;
        private Priority priority = Priority.Normal;

        public LayoutItemAppearanceObject(Session session)
            : base(session) {

        }
        public LayoutItemAppearanceObject(Session session, string name)
            : base(session, name) {

        }

        [ImmediatePostData]
        public Severity Severity {
            get { return severity; }
            set { SetPropertyValue(nameof(Severity), ref severity, value); }
        }
        [ImmediatePostData]
        public Priority Priority {
            get { return priority; }
            set { SetPropertyValue(nameof(Priority), ref priority, value); }
        }
        [ImmediatePostData]
        public FontStyleType FontStyle {
            get { return fontStyle; }
            set { SetPropertyValue(nameof(FontStyle), ref fontStyle, value); }
        }
        [Appearance("TargetFormattingProperty.Caption.Bold", AppearanceItemType.LayoutItem, "FontStyle = 'Bold'", FontStyle = DevExpress.Drawing.DXFontStyle.Bold)]
        [Appearance("TargetFormattingProperty.Caption.Italic", AppearanceItemType.LayoutItem, "FontStyle = 'Italic'", FontStyle = DevExpress.Drawing.DXFontStyle.Italic)]
        [Appearance("TargetFormattingProperty.Caption.Regular", AppearanceItemType.LayoutItem, "FontStyle = 'Regular'", FontStyle = DevExpress.Drawing.DXFontStyle.Regular)]
        [Appearance("TargetFormattingProperty.Caption.Strikeout", AppearanceItemType.LayoutItem, "FontStyle = 'Strikeout'", FontStyle = DevExpress.Drawing.DXFontStyle.Strikeout)]
        [Appearance("TargetFormattingProperty.Caption.Underline", AppearanceItemType.LayoutItem, "FontStyle = 'Underline'", FontStyle = DevExpress.Drawing.DXFontStyle.Underline)]
        [Appearance("TargetFormattingProperty.Caption.BackColor.Red", AppearanceItemType.LayoutItem, "Severity = 'Severe'", BackColor = "Red", FontColor = "Black", Priority = 1)]
        [Appearance("TargetFormattingProperty.Caption.Blue", AppearanceItemType.LayoutItem, "Priority = 'Low'", FontColor = "Blue")]
        [Appearance("TargetFormattingProperty.Caption.FontClor.Red", AppearanceItemType.LayoutItem, "Priority = 'High'", FontColor = "Red")]
        public string TargetFormattingProperty {
            get { return targetProperty; }
            set { SetPropertyValue(nameof(TargetFormattingProperty), ref targetProperty, value); }
        }
    }
}
