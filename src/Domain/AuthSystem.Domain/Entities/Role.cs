using AuthSystem.Domain.Common;

namespace AuthSystem.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; private set; }

    public Role(string name)
    {
        Name = name;
    }
}
