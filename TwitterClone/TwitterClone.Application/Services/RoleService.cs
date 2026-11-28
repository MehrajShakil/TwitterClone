using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Mappings;
using TwitterClone.Domain.Constants;

namespace TwitterClone.Application.Services
{
    public class RoleService : IRoleService
    {
        // Highest role first, so the page shows them in a sensible order.
        private static readonly string[] Order =
            { RoleNames.SuperAdmin, RoleNames.Admin, RoleNames.Moderator, RoleNames.User };

        private readonly IRoleRepository _roleRepository;

        public RoleService(
            IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public List<RoleDto> GetRoles()
        {
            return _roleRepository.GetRoles()
                .OrderBy(r =>
                {
                    var index = Array.IndexOf(Order, r.Name);
                    return index < 0 ? int.MaxValue : index; // unknown roles go last
                })
                .Select(r => r.ToDto())
                .ToList();
        }
    }
}
