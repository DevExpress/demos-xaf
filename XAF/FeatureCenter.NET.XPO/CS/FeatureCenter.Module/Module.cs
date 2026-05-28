using System;
using System.Collections.Generic;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Model.Core;
using DevExpress.ExpressApp.Model.NodeGenerators;
using DevExpress.ExpressApp.ReportsV2;
using DevExpress.ExpressApp.Updating;
using DevExpress.ExpressApp.Validation;
using DevExpress.Persistent.AuditTrail;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;
using FeatureCenter.Module.Actions;
using FeatureCenter.Module.NonPersistentObjects;
using FeatureCenter.Module.Reports;

namespace FeatureCenter.Module {
    public sealed partial class FeatureCenterModule : ModuleBase {
        private GlobalObjectStorage globalNonPersistentObjects;
        static FeatureCenterModule() {
            Hints.RegisterViewSpecificHints();
            DevExpress.ExpressApp.SystemModule.ObjectMethodActionsViewController.Enabled = false;
            ModelNodesGeneratorSettings.SetIdPrefix(typeof(FeatureCenter.Module.ConcurrentModifications.Person), "ConcurrentModifications.Person");
        }
        public FeatureCenterModule() {
            InitializeComponent();
            ModelMemberReadOnlyCalculator.AllowPersistentCustomProperties = true;
            AdditionalExportedTypes.Add(typeof(WinMessageOptions));
            AdditionalExportedTypes.Add(typeof(WebMessageOptions));
            AdditionalExportedTypes.Add(typeof(WelcomeObject));
        }

        private void Application_CustomizeFormattingCulture(object sender, CustomizeFormattingCultureEventArgs e) {
            e.FormattingCulture.NumberFormat.CurrencySymbol = System.Globalization.CultureInfo.GetCultureInfo("en-US").NumberFormat.CurrencySymbol;
        }
        private void application_CustomProcessShortcut(object sender, CustomProcessShortcutEventArgs e) {
            if(e.Shortcut != null && !string.IsNullOrEmpty(e.Shortcut.ViewId)) {
                IModelView modelView = Application.FindModelView(e.Shortcut.ViewId);
                if(modelView is IModelObjectView) {
                    ITypeInfo typeInfo = ((IModelObjectView)modelView).ModelClass.TypeInfo;
                    AutoCreatableObjectAttribute attribute = typeInfo.FindAttribute<AutoCreatableObjectAttribute>(true);
                    if(attribute != null && attribute.AutoCreatable) {
                        IObjectSpace objSpace = Application.CreateObjectSpace(typeInfo.Type);
                        object obj;
                        if(typeof(XPBaseObject).IsAssignableFrom(typeInfo.Type) ||
                            (typeInfo.IsInterface && typeInfo.IsDomainComponent)) {
                            obj = objSpace.FindObject(typeInfo.Type, null);
                            if(obj == null) {
                                obj = objSpace.CreateObject(typeInfo.Type);
                            }
                        }
                        else {
                            if(typeInfo.Type == typeof(WelcomeObject)) {
                                obj = WelcomeObject.Instance;
                            }
                            else {
                                obj = Activator.CreateInstance(typeInfo.Type);
                            }
                        }
                        //obj = typeof(BaseObject).IsAssignableFrom(typeInfo.Type) ? objSpace.CreateObject(typeInfo.Type) : Activator.CreateInstance(typeInfo.Type);
                        DetailView detailView = Application.CreateDetailView(objSpace, obj, true);
                        if(attribute.ViewEditMode == ViewEditMode.Edit) {
                            detailView.ViewEditMode = DevExpress.ExpressApp.Editors.ViewEditMode.Edit;
                        }
                        e.View = detailView;
                        e.Handled = true;
                    }
                }
            }
        }
        private void Application_ObjectSpaceCreated(object sender, ObjectSpaceCreatedEventArgs e) {
            CompositeObjectSpace compositeObjectSpace = e.ObjectSpace as CompositeObjectSpace;
            if(compositeObjectSpace != null) {
                if(!(compositeObjectSpace.Owner is CompositeObjectSpace)) {
                    compositeObjectSpace.PopulateAdditionalObjectSpaces((XafApplication)sender);
                }
                compositeObjectSpace.AutoRefreshAdditionalObjectSpaces = true;
            }
            NonPersistentObjectSpace nonPersistentObjectSpace = e.ObjectSpace as NonPersistentObjectSpace;
            if(nonPersistentObjectSpace != null) {
                nonPersistentObjectSpace.ModifiedChanging += NonPersistentObjectSpace_ModifiedChanging;
                new NonPersistentObjectSpaceExtender(nonPersistentObjectSpace, globalNonPersistentObjects);
            }
        }
        private void NonPersistentObjectSpace_ModifiedChanging(object sender, ObjectSpaceModificationEventArgs e) {
            if(e.Object is BaseNonPersistentClass) {
                e.Cancel = false;
            }
        }
        private void AuditTrailServiceInstance_QueryCurrentUserName(object sender, QueryCurrentUserNameEventArgs e) {
            //Do not remove this line. Usually, the current user name is supplied by an XAF application's Security System. 
            //However, the FeatureCenter demo doesn't use the Security System module. 
            //That's why we have to use the WindowsIdentity, to get the current user name.
#pragma warning disable CA1416
            e.CurrentUserName = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
#pragma warning restore CA1416
        }
        private void AuditTrailServiceInstance_CustomizeAuditTrailSettings(object sender, CustomizeAuditTrailSettingsEventArgs e) {
            e.AuditTrailSettings.Clear();
            e.AuditTrailSettings.AddType(typeof(FeatureCenter.Module.Audit.SimplePropertiesAuditedObject), true);
            e.AuditTrailSettings.AddType(typeof(FeatureCenter.Module.Audit.CollectionPropertiesAuditedObject), true);
            e.AuditTrailSettings.AddType(typeof(FeatureCenter.Module.Audit.AuditSettingsObject), new string[] { "Name", "AuditedProperty" });
            e.AuditTrailSettings.AddType(typeof(FeatureCenter.Module.Audit.ObjectAuditingModesObject), true);
        }
        private void CustomizeAppearanceDemoObject(ITypeInfo ti) {
            if(ti != null) {
                IMemberInfo mi1 = ti.FindMember("HideSimpleLayoutItem");
                if(mi1 == null) {
                    mi1 = ti.CreateMember("HideSimpleLayoutItem", typeof(bool));
                    mi1.AddAttribute(new ImmediatePostDataAttribute());
                    mi1.AddAttribute(new VisibleInListViewAttribute(false));
                    mi1.AddAttribute(new VisibleInLookupListViewAttribute(false));
                }
                IMemberInfo mi2 = ti.FindMember("HideSimpleLayoutGroup");
                if(mi2 == null) {
                    mi2 = ti.CreateMember("HideSimpleLayoutGroup", typeof(bool));
                    mi2.AddAttribute(new ImmediatePostDataAttribute());
                    mi2.AddAttribute(new VisibleInListViewAttribute(false));
                    mi2.AddAttribute(new VisibleInLookupListViewAttribute(false));
                }
                IMemberInfo mi3 = ti.FindMember("HideTabPageGroup");
                if(mi3 == null) {
                    mi3 = ti.CreateMember("HideTabPageGroup", typeof(bool));
                    mi3.AddAttribute(new ImmediatePostDataAttribute());
                    mi3.AddAttribute(new VisibleInListViewAttribute(false));
                    mi3.AddAttribute(new VisibleInLookupListViewAttribute(false));
                }
            }
        }
        private void CreateGlobalNonPersistentObjects() {
            globalNonPersistentObjects = new GlobalObjectStorage();

            SimpleNonPersistentClass simpleNonPersistentClass = new SimpleNonPersistentClass(0, "Simple Non-Persistent Object");
            NonPersistentClassWithNonPersistentCollection nonPersistentClassWithNonPersistentCollection = new NonPersistentClassWithNonPersistentCollection(1, "Non-Persistent Object with a Non-Persistent Collection");
            NonPersistentClassWithPersistentProperty nonPersistentClassWithPersistentProperty = new NonPersistentClassWithPersistentProperty(2, "First Non-Persistent Object with a Persistent Property");
            NonPersistentClassWithPersistentProperty nonPersistentClassWithPersistentProperty1 = new NonPersistentClassWithPersistentProperty(3, "Second Non-Persistent Object with a Persistent Property");

            globalNonPersistentObjects.Add(simpleNonPersistentClass);
            globalNonPersistentObjects.Add(nonPersistentClassWithNonPersistentCollection);
            globalNonPersistentObjects.Add(nonPersistentClassWithPersistentProperty);
            globalNonPersistentObjects.Add(nonPersistentClassWithPersistentProperty1);

            nonPersistentClassWithNonPersistentCollection.AddNonPersistentClassWithPersistentProperty(nonPersistentClassWithPersistentProperty);
            nonPersistentClassWithNonPersistentCollection.AddNonPersistentClassWithPersistentProperty(nonPersistentClassWithPersistentProperty1);
        }
        protected override IEnumerable<Type> GetDeclaredExportedTypes() {
            List<Type> declaredExportedTypes = new List<Type>(base.GetDeclaredExportedTypes());
            declaredExportedTypes.Add(typeof(OidGenerator));
            declaredExportedTypes.Add(typeof(MessageOptions));
            declaredExportedTypes.Add(typeof(DashboardData));
            return declaredExportedTypes;
        }
        public override void Setup(ApplicationModulesManager moduleManager) {
            base.Setup(moduleManager);
            ValidationRulesRegistrator.RegisterRule(moduleManager, typeof(FeatureCenter.Module.Validation.RuleStringLengthComparison), typeof(FeatureCenter.Module.Validation.IRuleStringLengthComparisonProperties));
            ValidationRulesRegistrator.RegisterRule(moduleManager, typeof(FeatureCenter.Module.Validation.CodeRuleObjectIsValidRule), typeof(DevExpress.Persistent.Validation.IRuleBaseProperties));
        }
        //protected override void CustomizeModelApplicationCreatorProperties(ModelApplicationCreatorProperties creatorProperties) {
        //    base.CustomizeModelApplicationCreatorProperties(creatorProperties);
        //    creatorProperties.RegisterObject(
        //        typeof(DevExpress.ExpressApp.Validation.IModelRuleBase),
        //        typeof(FeatureCenter.Module.Validation.RuleStringLengthComparison),
        //        typeof(FeatureCenter.Module.Validation.IRuleStringLengthComparisonProperties));
        //    creatorProperties.RegisterObject(
        //        typeof(DevExpress.ExpressApp.Validation.IModelRuleBase),
        //        typeof(FeatureCenter.Module.Validation.CodeRuleObjectIsValidRule),
        //        typeof(DevExpress.Persistent.Validation.IRuleBaseProperties));
        //}
        protected override ModuleTypeList GetRequiredModuleTypesCore() {
            ModuleTypeList moduleTypeList = base.GetRequiredModuleTypesCore();
            moduleTypeList.Add(typeof(DevExpress.ExpressApp.ConditionalAppearance.ConditionalAppearanceModule));
            moduleTypeList.Add(typeof(DevExpress.ExpressApp.SystemModule.SystemModule));
            return moduleTypeList;
        }
        public override void AddGeneratorUpdaters(ModelNodesGeneratorUpdaters updaters) {
            base.AddGeneratorUpdaters(updaters);
            updaters.Add(new ModelImageSourcesUpdater());
            updaters.Add(new CustomDetailViewItemsGenarator());
            updaters.Add(new CustomModelViewsUpdater());
            updaters.Add(new CustomBOModelUpdater());
            updaters.Add(new CustomBOModelMemberUpdater());
            updaters.Add(new CustomDetailViewLayoutGenarator());
        }
        public override void Setup(XafApplication application) {
            base.Setup(application);

            Application.CustomizeFormattingCulture += new EventHandler<CustomizeFormattingCultureEventArgs>(Application_CustomizeFormattingCulture);
            Application.CustomProcessShortcut += new EventHandler<CustomProcessShortcutEventArgs>(application_CustomProcessShortcut);
            CreateGlobalNonPersistentObjects();
            Application.ObjectSpaceCreated += Application_ObjectSpaceCreated;
            AuditTrailService.GetService(Application.ServiceProvider).TimestampStrategy = new LocalAuditTimestampStrategy();
            AuditTrailService.GetService(Application.ServiceProvider).QueryCurrentUserName += new QueryCurrentUserNameEventHandler(AuditTrailServiceInstance_QueryCurrentUserName);
            AuditTrailService.GetService(Application.ServiceProvider).CustomizeAuditTrailSettings += new CustomizeAuditSettingsEventHandler(AuditTrailServiceInstance_CustomizeAuditTrailSettings);
        }
        public override void CustomizeTypesInfo(ITypesInfo typesInfo) {
            base.CustomizeTypesInfo(typesInfo);
            CustomizeAppearanceDemoObject(typesInfo.FindTypeInfo(typeof(FeatureCenter.Module.ConditionalAppearance.ConditionalAppearanceHideShowEditorsObject)));
            ITypeInfo typeInfo = typesInfo.FindTypeInfo(typeof(FeatureCenter.Module.Messages.Messages));
        }
        public override void ExtendModelInterfaces(ModelInterfaceExtenders extenders) {
            base.ExtendModelInterfaces(extenders);
            extenders.Add<IModelMember, IModelMemberExtender>();
            extenders.Add<IModelPropertyEditor, IModelPropertyEditorClassMemberExtender>();
            extenders.Add<IModelLayoutGroup, IModelLayoutGroupExtender>();
        }
        public override IEnumerable<ModuleUpdater> GetModuleUpdaters(IObjectSpace objectSpace, Version versionFromDB) {
            ModuleUpdater updater = new Updater(Application, objectSpace, versionFromDB);
            PredefinedReportsUpdater predefinedReportsUpdater =
                new PredefinedReportsUpdater(Application, objectSpace, versionFromDB);
            predefinedReportsUpdater.AddPredefinedReport<ContactReport>(
            "Contacts Report", typeof(ContactForReport), true);
            return new ModuleUpdater[] { updater, predefinedReportsUpdater };
        }
    }

    public class ModelImageSourcesUpdater : ModelNodesGeneratorUpdater<ImageSourceNodesGenerator> {
        public override void UpdateNode(ModelNode node) {
            IModelAssemblyResourceImageSource customImages = (IModelAssemblyResourceImageSource)node[CustomImages.CustomImagesAssemblyInfo.AssemblyName];
            if(customImages == null) {
                customImages = node.AddNode<IModelAssemblyResourceImageSource>(CustomImages.CustomImagesAssemblyInfo.AssemblyName);
                customImages.Index = node.NodeCount - 1;
            }
            customImages.Folder = "Images";
        }
    }


}
