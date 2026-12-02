using System;
using System.Collections.Generic;
using System.Text;

namespace RemoteAccess.Data.DataProviders.Users.Model
{
    public class UserShortModel
    {
        public Guid Id { get; init; }

        public string Login { get; init; } = string.Empty;
    }
}
