using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;

namespace MainDemo.Module.BusinessObjects;

[DefaultProperty(nameof(Subject))]
[ImageName("BO_Task")]
public class Task : BaseObject {
    private bool isLoading;
    private string subject;
    private string description;
    private DateTime dueDate;
    private DateTime startDate;
    private TaskStatus status = TaskStatus.NotStarted;
    private Int32 percentCompleted;
    private DateTime _dateCompleted;
    private Party assignedTo;
    [SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
    [Persistent("DateCompleted")]
    private DateTime dateCompleted {
        get { return _dateCompleted; }
        set {
            if(isLoading) {
                _dateCompleted = value;
            }
        }
    }
    public Task(Session session) : base(session) { }

    protected override void OnLoading() {
        isLoading = true;
        base.OnLoading();
    }
    protected override void OnLoaded() {
        base.OnLoaded();
        isLoading = false;
    }

    [Action(ImageName = "State_Task_Completed")]
    public void MarkCompleted() {
        Status = TaskStatus.Completed;
    }
    public string Subject {
        get { return subject; }
        set { SetPropertyValue(nameof(Subject), ref subject, value); }
    }
    [Size(SizeAttribute.Unlimited), ObjectValidatorIgnoreIssue(typeof(ObjectValidatorLargeNonDelayedMember))]
    public string Description {
        get { return description; }
        set { SetPropertyValue(nameof(Description), ref description, value); }
    }
    public DateTime DueDate {
        get { return dueDate; }
        set { SetPropertyValue(nameof(DueDate), ref dueDate, value); }
    }
    public DateTime StartDate {
        get { return startDate; }
        set { SetPropertyValue(nameof(StartDate), ref startDate, value); }
    }
    public Party AssignedTo {
        get { return assignedTo; }
        set { SetPropertyValue(nameof(AssignedTo), ref assignedTo, value); }
    }
    public TaskStatus Status {
        get { return status; }
        set {
            if(SetPropertyValue(nameof(Status), ref status, value)) {
                if(IsLoading)
                    return;
                switch(status) {
                    case TaskStatus.NotStarted:
                        PercentCompleted = 0;
                        break;
                    case TaskStatus.Completed:
                        PercentCompleted = 100;
                        break;
                    case TaskStatus.InProgress:
                        if(PercentCompleted == 100)
                            PercentCompleted = 75;
                        break;
                    case TaskStatus.WaitingForSomeoneElse:
                    case TaskStatus.Deferred:
                        if(PercentCompleted == 100)
                            PercentCompleted = 0;
                        break;
                }
                CheckDateCompleted();
            }
        }
    }
    private void CheckDateCompleted() {
        if(Status == TaskStatus.Completed) {
            dateCompleted = DateTime.Now;
        }
        else {
            dateCompleted = DateTime.MinValue;
        }
    }
    public Int32 PercentCompleted {
        get { return percentCompleted; }
        set {
            if(SetPropertyValue(nameof(PercentCompleted), ref percentCompleted, value)) {
                if(IsLoading)
                    return;
                if(percentCompleted == 100)
                    status = TaskStatus.Completed;
                if(percentCompleted == 0)
                    status = TaskStatus.NotStarted;
                if((percentCompleted > 0) && (percentCompleted < 100))
                    status = TaskStatus.InProgress;
                CheckDateCompleted();
            }
        }
    }
    public DateTime DateCompleted {
        get { return dateCompleted; }
    }
}
