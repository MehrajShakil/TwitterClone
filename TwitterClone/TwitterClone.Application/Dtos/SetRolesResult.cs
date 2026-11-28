using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwitterClone.Application.Dtos
{
    public enum SetRolesStatus { Ok, NotFound, InvalidRole, NotAllowed }

    public class SetRolesResult
    {
        public SetRolesStatus Status { get; init; }
        public UserDto? User { get; init; }
        public string? Error { get; init; }

        public static SetRolesResult Ok(UserDto user) => new() { Status = SetRolesStatus.Ok, User = user };
        public static SetRolesResult NotFound() => new() { Status = SetRolesStatus.NotFound };
        public static SetRolesResult Invalid(string error) => new() { Status = SetRolesStatus.InvalidRole, Error = error };
        public static SetRolesResult NotAllowed(string error) => new() { Status = SetRolesStatus.NotAllowed, Error = error };
    }
}
