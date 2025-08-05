using System.ComponentModel.DataAnnotations.Schema;

namespace freeCodeCompCrashCourse.Models
{
    public class SerialNumber
    {


        public int Id { get; set; }

        public string Name { get; set; }

        public int? ItemId { get; set; }

        [ForeignKey(nameof(ItemId))]
        public Item? item { get; set; }




    }
}
