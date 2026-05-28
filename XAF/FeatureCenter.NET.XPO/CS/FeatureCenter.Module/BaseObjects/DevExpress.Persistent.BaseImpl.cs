using System;
using System.ComponentModel;
using DevExpress.Persistent.Base;
using DevExpress.Xpo;

namespace DevExpress.Persistent.BaseImpl {
    [DefaultProperty(nameof(Text))]
    public class Note : BaseObject {
        private String author;
        private DateTime dateTime;
        private String text;
        public Note(Session session) : base(session) { }
        public String Author {
            get { return author; }
            set { SetPropertyValue(nameof(Author), ref author, value); }
        }
        public DateTime DateTime {
            get { return dateTime; }
            set { SetPropertyValue(nameof(DateTime), ref dateTime, value); }
        }
        [Size(SizeAttribute.Unlimited), ObjectValidatorIgnoreIssue(typeof(ObjectValidatorLargeNonDelayedMember))]
        public String Text {
            get { return text; }
            set { SetPropertyValue(nameof(Text), ref text, value); }
        }
    }

    public enum TaskStatus {
        [ImageName("State_Task_NotStarted")]
        NotStarted,
        [ImageName("State_Task_InProgress")]
        InProgress,
        [ImageName("State_Task_WaitingForSomeoneElse")]
        WaitingForSomeoneElse,
        [ImageName("State_Task_Deferred")]
        Deferred,
        [ImageName("State_Task_Completed")]
        Completed
    }

    class TaskImpl {
        private bool isLoading;
        private string subject;
        private string description;
        private DateTime dueDate;
        private DateTime startDate;
        private TaskStatus status = TaskStatus.NotStarted;
        private Int32 percentCompleted;
        private DateTime dateCompleted;
        private void CheckDateCompleted() {
            if(Status == TaskStatus.Completed) {
                dateCompleted = DateTime.Now;
            }
            else {
                dateCompleted = DateTime.MinValue;
            }
        }

        public void MarkCompleted() {
            Status = TaskStatus.Completed;
        }

        public string Subject {
            get { return subject; }
            set { subject = value; }
        }
        public string Description {
            get { return description; }
            set { description = value; }
        }
        public DateTime DueDate {
            get { return dueDate; }
            set { dueDate = value; }
        }
        public DateTime StartDate {
            get { return startDate; }
            set { startDate = value; }
        }
        public TaskStatus Status {
            get { return status; }
            set {
                if(status != value) {
                    status = value;
                    if(IsLoading)
                        return;

                    switch(status) {
                        case TaskStatus.NotStarted:
                            percentCompleted = 0;
                            break;
                        case TaskStatus.Completed:
                            percentCompleted = 100;
                            break;
                        case TaskStatus.InProgress:
                            if(percentCompleted == 100)
                                percentCompleted = 75;
                            break;
                        case TaskStatus.WaitingForSomeoneElse:
                        case TaskStatus.Deferred:
                            if(percentCompleted == 100)
                                percentCompleted = 0;
                            break;
                    }
                    CheckDateCompleted();
                }
            }
        }
        public Int32 PercentCompleted {
            get { return percentCompleted; }
            set {
                if(percentCompleted != value) {
                    percentCompleted = value;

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
            set {
                if(isLoading) {
                    dateCompleted = value;
                }
            }
        }
        public bool IsLoading {
            get { return isLoading; }
            set { isLoading = value; }
        }

    }
}
