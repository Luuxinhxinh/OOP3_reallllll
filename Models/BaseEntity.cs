using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP3.Models
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public BaseEntity(int id)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException("Id must > 0");
            Id = id;
        }
    }
}


