using System.ComponentModel.DataAnnotations.Schema;

namespace freeCodeCompCrashCourse.Models
{
    public class ItemClient
    {

        public int ItemId { get; set; }
        //[ForeignKey("ItemId")]
        public Item Item { get; set; }

        public int ClienId { get; set; }
        public Client Client { get; set; }

    }
}
