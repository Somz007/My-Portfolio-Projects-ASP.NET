using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EagerLoading.Models
{
    public class Group
    {
        [Key]
        public virtual int GroupId { get; set; }

        [DisplayName("Group Name")]
        public virtual string GroupName { get; set; }

        [DisplayName("Group Description")]
        public virtual string GroupDescription { get; set; }

        // Navigation Property to Child objects
        public virtual List<Item> GroupItems { get; set; }

    }
}