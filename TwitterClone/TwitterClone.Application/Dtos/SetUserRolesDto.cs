using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwitterClone.Application.Dtos
{
    public class SetUserRolesDto
    {
        // The complete list of roles. "User" is always added.
        [Required]
        public List<string> Roles { get; set; } = new List<string>();
    }
}
