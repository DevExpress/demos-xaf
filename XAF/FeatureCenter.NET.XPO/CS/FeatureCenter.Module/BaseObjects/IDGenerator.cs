using System;
using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using DevExpress.Xpo.DB.Exceptions;

namespace DevExpress.Persistent.BaseImpl {
    [MemberDesignTimeVisibility(false)]
    public class ServerPrefix : XPObject {
        private string prefix;
        public ServerPrefix(Session session) : base(session) { }
        public string Prefix {
            get { return prefix; }
            set { SetPropertyValue(nameof(Prefix), ref prefix, value); }
        }
    }

    [Persistent("IDGeneratorTable")]
    [MemberDesignTimeVisibility(false)]
    public class OidGenerator : XPBaseObject {
        private Guid id;
        private string type;
        private string prefix;
        private int oid;
        public OidGenerator(Session session) : base(session) { }
        [Persistent("ID"), Key(true)]
        public Guid ID {
            get { return id; }
            set { SetPropertyValue(nameof(ID), ref id, value); }
        }
        // Some db-providers have a limitation for index length. So don't make an index for the Type+Prfix fields pair.
        [Size(254)/*, Indexed("Prefix", Unique = true)*/]
        public string Type {
            get { return type; }
            set { SetPropertyValue(nameof(Type), ref type, value); }
        }
        public string Prefix {
            get { return prefix; }
            set { SetPropertyValue(nameof(Prefix), ref prefix, value); }
        }
        public int Oid {
            get { return oid; }
            set { SetPropertyValue(nameof(Oid), ref oid, value); }
        }
    }

    //there is no documentation for the class: https://search.devexpress.com/?q=DistributedIdGeneratorHelper&m=Documentation
    // Your search did not match any documents.
    // T148114, T148950, T262547, T168565, T106635
    //comments for E4904, E2829:
    //- where and how to enter a method call in the BO: AfterConstruction, OnSaving or other code? - Q263839, T251552, T123234, etc.
    //- how to avoid generating a new value when saving changes, when deleting an object, when rolling back a new object, when deleting the last saved object?
    //- how to properly handle database errors when saving and avoid generating a new value? - T304004
    //- how to set the initial value?
    //- how to correctly use the class together with the IsRequired/Unique attribute of the validation module? - T165328
    //- how to use for DomainComponents and SharedParts? - Q552800, ex comments
    //- how to use security in an application with an integrated/clientserver (do I need to configure rights, how to call the method correctly, how to take into account possible security errors and not get generator passes)?
    //- how to configure the application to use this class (“invalid object dbo.IDGeneratorTable error”)? - Q527382, T111934, T244936
    //- what is suggested for this scenario when using EF? - T244596
    public static class DistributedIdGeneratorHelper {
        public const int MaxIdGenerationAttemptsCounter = 7;
        public static int Generate(IDataLayer idGeneratorDataLayer, string seqType, string serverPrefix) {
            return Generate(idGeneratorDataLayer, seqType, serverPrefix, null);
        }
        public static int Generate(IDataLayer idGeneratorDataLayer, string seqType, string serverPrefix, IServiceProvider serviceProvider) {
            for(int attempt = 1; ; ++attempt) {
                try {
                    using(Session generatorSession = new Session(serviceProvider, idGeneratorDataLayer)) {
                        return GetOid(seqType, serverPrefix, generatorSession);
                    }
                }
                catch(LockingException) {
                    if(attempt >= MaxIdGenerationAttemptsCounter)
                        throw;
                }
            }
        }

        //
        // Medium trust level denies access to the WeakReference class.
        // Thanks, Dan.
        //
        //[ThreadStatic]
        //static WeakReference cachedDataLayer = new WeakReference(null);
        public static int Generate(IDataLayer idGeneratorDataLayer, string seqType) {
            //object prevDataLayer = cachedDataLayer.Target;
            //string serverPrefix = cachedServerPrefix;
            //if(!ReferenceEquals(prevDataLayer, idGeneratorDataLayer)) {
            //using(Session sess = new Session(idGeneratorDataLayer)) {
            //    ServerPrefix prefixRecord = sess.FindObject<ServerPrefix>(null);
            //    if(prefixRecord == null) {
            //        prefixRecord = new ServerPrefix(sess);
            //        prefixRecord.Prefix = "A";
            //        prefixRecord.Save();
            //    }
            //    //cachedDataLayer.Target = idGeneratorDataLayer;
            //}
            //}
            return Generate(idGeneratorDataLayer, seqType, null);
        }

        //In the middle tier application, you must give rights to the OidGenerator class
        public static int Generate(Session session, string seqType, string serverPrefix) {

            for(int attempt = 1; ; ++attempt) {
                try {
                    using(Session generatorSession = CreateGeneratorSession(session)) {
                        return GetOid(seqType, serverPrefix, generatorSession);
                    }
                }
                catch(LockingException) {
                    if(attempt >= MaxIdGenerationAttemptsCounter)
                        throw;
                }
            }
        }

        private static int GetOid(string seqType, string serverPrefix, Session generatorSession) {
            CriteriaOperator serverPrefixCriteria;
            if(serverPrefix == null) {
                serverPrefixCriteria = new NullOperator("Prefix");
            }
            else {
                serverPrefixCriteria = new BinaryOperator("Prefix", serverPrefix);
            }
            OidGenerator generator = generatorSession.FindObject<OidGenerator>(
                new GroupOperator(new BinaryOperator("Type", seqType), serverPrefixCriteria));
            if(generator == null) {
                generator = new OidGenerator(generatorSession);
                generator.Type = seqType;
                generator.Prefix = serverPrefix;
            }
            generator.Oid++;
            generator.Save();
            return generator.Oid;
        }
        private static Session CreateGeneratorSession(Session session) {
            Session parentSession = GetRealSession(session);
            Session generatorSession;
            if(parentSession.ObjectLayer != null) {
                generatorSession = new Session(parentSession.ServiceProvider, parentSession.ObjectLayer);
            }
            else {
                generatorSession = new Session(parentSession.ServiceProvider, parentSession.DataLayer);
            }
            return generatorSession;
        }
        private static Session GetRealSession(Session session) {
            Session realSession = session;
            if(session.ObjectLayer is SessionObjectLayer) {
                realSession = GetRealSession(((SessionObjectLayer)session.ObjectLayer).ParentSession);
            }
            return realSession;
        }
    }
}
