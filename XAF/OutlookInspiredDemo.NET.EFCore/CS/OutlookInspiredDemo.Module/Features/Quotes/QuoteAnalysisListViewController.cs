using DevExpress.Data.Filtering;
using DevExpress.Data.Linq;
using DevExpress.Data.Linq.Helpers;
using DevExpress.ExpressApp;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Module.Features.Quotes{
    public class QuoteAnalysisListViewController:ObjectViewController<ListView,QuoteAnalysis>{
        protected override void OnActivated(){
            base.OnActivated();
            var nonPersistentObjectSpace = ((NonPersistentObjectSpace)View.ObjectSpace);
            nonPersistentObjectSpace.ObjectsGetting+=OnObjectsGetting;
            nonPersistentObjectSpace.ObjectsCountGetting+=NonPersistentObjectSpaceOnObjectsCountGetting;
            View.CollectionSource.ResetCollection(true);
        }

        protected override void OnDeactivated(){
            base.OnDeactivated();
            var nonPersistentObjectSpace = ((NonPersistentObjectSpace)View.ObjectSpace);
            nonPersistentObjectSpace.ObjectsGetting-=OnObjectsGetting;
            nonPersistentObjectSpace.ObjectsCountGetting-=NonPersistentObjectSpaceOnObjectsCountGetting;
        }
        
        private void NonPersistentObjectSpaceOnObjectsCountGetting(object sender, ObjectsCountGettingEventArgs e){
            e.Count = ObjectSpace.GetObjectsCount(typeof(Quote), (CriteriaOperator)e.Criteria);
        }

        private void OnObjectsGetting(object sender, ObjectsGettingEventArgs e){
            var criteriaToExpressionConverter = new CriteriaToExpressionConverter();
            var quotes = ObjectSpace.GetObjectsQuery<Quote>();
            if(View.CollectionSource.Criteria.Keys.Count > 0) {
                quotes = (IQueryable<Quote>)quotes.AppendWhere(criteriaToExpressionConverter,
                    new GroupOperator(GroupOperatorType.And, View.CollectionSource.Criteria.Values));
            }
            e.Objects = quotes
                .Select(quote => new{
                    quote.CustomerStore.State, quote.CustomerStore.City,
                    quote.Opportunity, quote.Total, quote.Date
                })
                .ToArray()
                .Select((t, i) => new QuoteAnalysis() {
                    Total = t.Total, Opportunity = t.Opportunity,
                    State = t.State, City = t.City, ID = i, Date = t.Date
                }).ToArray();
        }
    }
}
