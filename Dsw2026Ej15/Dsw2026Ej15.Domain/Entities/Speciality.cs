using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dsw2026Ej15.Domain.Entities
{
    public class Speciality : BaseEntity
    {
        public string Name { get; init; }
        public string Description { get; init; }

#pragma warning disable CS8618
        private Speciality()
        {
        }
#pragma warning restore CS8618

        public Speciality(string name, string description, Guid? id = null): base(id)
        {
            Name = name;
            Description = description;
        }
    }
}
