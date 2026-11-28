using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwitterClone.Application.Dtos
{
    public class RoleDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public List<string> Permissions { get; set; } = new List<string>();

        // False for SuperAdmin: only the configuration grants it.
        public bool Assignable { get; set; }
    }
}
