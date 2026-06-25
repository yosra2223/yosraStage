using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class DeleteTypeMedicamentCommand : IRequest<bool>
{
    public int Id { get; set; }
}
