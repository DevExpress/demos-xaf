using System;
using System.ComponentModel;
using DevExpress.ExpressApp.Filtering;
using DevExpress.ExpressApp.Xpo;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;

namespace MainDemo.Module.BusinessObjects;

[DefaultProperty(nameof(FullName))]
[ImageName("BO_Person")]
[CalculatedPersistentAlias(nameof(FullName), nameof(FullNamePersistentAlias))]
public class Person : Party {
    private const string defaultFullNameFormat = "{FirstName} {MiddleName} {LastName}";
    private const string defaultFullNamePersistentAlias = "concat(FirstName,' ', MiddleName,' ', LastName)";
    private static string fullNameFormat;
    private string firstName = "";
    private string lastName = "";
    private string middleName = "";
    private DateTime birthday;
    private string email = "";
    static Person() {
        fullNameFormat = defaultFullNameFormat;
    }
    private static string fullNamePersistentAlias = defaultFullNamePersistentAlias;
    public static string FullNamePersistentAlias {
        get { return fullNamePersistentAlias; }
    }
    public static void SetFullNameFormat(string format, string persistentAlias) {
        fullNameFormat = format;
        fullNamePersistentAlias = persistentAlias;
    }
    public Person(Session session) : base(session) { }
    public string FirstName {
        get { return firstName; }
        set { SetPropertyValue(nameof(FirstName), ref firstName, value); }
    }
    public string LastName {
        get { return lastName; }
        set { SetPropertyValue(nameof(LastName), ref lastName, value); }
    }
    public string MiddleName {
        get { return middleName; }
        set { SetPropertyValue(nameof(MiddleName), ref middleName, value); }
    }
    public DateTime Birthday {
        get { return birthday; }
        set { SetPropertyValue(nameof(Birthday), ref birthday, value); }
    }
    [SearchMemberOptions(SearchMemberMode.Include)]
    public string FullName {
        get { return GetFullName(); }
    }
    protected virtual string GetFullName() {
        return ObjectFormatter.Format(fullNameFormat, this, EmptyEntriesMode.RemoveDelimiterWhenEntryIsEmpty);
    }
    protected override string GetDisplayName() {
        return GetFullName();
    }
    [Size(255)]
    public string Email {
        get { return email; }
        set { SetPropertyValue(nameof(Email), ref email, value); }
    }
}
