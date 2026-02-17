using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EagerLoading.Models
{
    public class Item
    {
        [Key]
        public virtual int ItemId { get; set; } // PK
        public virtual int GroupId { get; set; } // FK

        [DisplayName("Item Name")]
        public virtual string ItemName { get; set; }

        [DisplayName("Item Price")]
        public virtual decimal ItemPrice { get; set; }


        // Navigation Property to Parent object
        public virtual Group ParentGroup { get; set; }

    }
}