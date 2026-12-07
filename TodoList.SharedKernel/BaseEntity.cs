using System.ComponentModel.DataAnnotations;

namespace TodoList.SharedKernel
{
    public abstract class BaseEntity
    {
        
        public string DeleteFlag{get; set;} = "0";
        [ConcurrencyCheck]
        public int RecordVersion { get; set; }
        public string CreateId {get; set;} = "";
        public DateTime CreateDateTime {get; set;} 
        public string UpdateId {get; set;} = "";
        public DateTime UpdateDateTime {get; set;}
    }
}