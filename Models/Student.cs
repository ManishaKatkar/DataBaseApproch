namespace DataBaseApproch.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Student
    {
        public int id { get; set; }

        public string name { get; set; }

        public string Adress { get; set; }

        public int Marks { get; set; }
    }
}
