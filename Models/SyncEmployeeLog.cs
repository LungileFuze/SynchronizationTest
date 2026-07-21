using System.ComponentModel.DataAnnotations;

namespace FleetManagement.Models
{

    public class SyncEmployeeLog
    {
        [Key]
        public int Id { get; set; }

        public DateTime SyncStarted { get; set; }
        public DateTime SyncCompleted { get; set; }
        public long DurationMilliseconds { get; set; }
        public int Inserted { get; set; }

        public int Updated { get; set; }

        public int Inactivated { get; set; }

        public bool IsSuccessful { get; set; }

        public string? ErrorMessage { get; set; }



 

        

     
    }
}
